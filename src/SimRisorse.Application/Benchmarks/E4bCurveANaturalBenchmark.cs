using System.Globalization;
using System.Text;
using SimRisorse.Application.Scenarios;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using SimRisorse.Core.Research;
using SimRisorse.Core.Sessions;

namespace SimRisorse.Application.Benchmarks;

public enum E4bPaymentRegime
{
    /// <summary>Prices before RC107 and no research for the Base mint.</summary>
    HistoricalAtomic,
    /// <summary>The playable v15 rules, one payment per building.</summary>
    CurveAAtomic,
    /// <summary>The playable v15 rules, but the mints are funded through the RC94-RC98 escrow.</summary>
    CurveAInstallments
}

public sealed record E4bCurveANaturalEvent(int ElapsedSeconds, string Action, ResourceBundle Paid);

public sealed record E4bCurveANaturalRun(string RegimeId, int ExtraMaterialCrews, int Researchers,
    int HorizonSeconds, bool Diagnostic, string Outcome, string PendingAction, string LastWait,
    int? ExtractionResearchSeconds, int? IndustryResearchSeconds, int? FirstMintBuiltSeconds, int? FirstCoinsSeconds,
    int? SecondMintBuiltSeconds, int? TwoMintsRunningSeconds,
    int Warehouses, int WarehousesAtFirstMint, int SmallHouses, int LargeHouses, int Population,
    decimal PlanksPaid, decimal StonePaid, int InstallmentsPaid,
    int WaitingMaterialsSeconds, int WaitingPopulationSeconds, int WaitingResearchSeconds,
    int SaturatedSeconds, IReadOnlyList<E4bCurveANaturalEvent> Events);

/// <summary>
/// RC106/P2: unfunded v15 campaigns that really PAY Curve A, up to two running
/// ten-worker mints. Nothing is granted and no player save is involved. The rules are
/// those of the playable v15; the policy is one script: a timeout is not a softlock
/// and a completion time is not an optimum.
/// </summary>
public static class E4bCurveANaturalBenchmark
{
    public const string Version = "e4b-curve-a-natural-2";
    internal const string FullOutput = "await-full-output";
    public const int DefaultHorizonSeconds = 57600;
    public const int DecisionIntervalSeconds = 60;
    public static IReadOnlyList<int> CrewCounts { get; } = [0, 1, 2, 4, 8];

    /// <summary>One school trains one student at a time and seats two researchers.</summary>
    public static IReadOnlyList<string> ResearchSteps(int researchers)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(researchers);
        return [.. Enumerable.Repeat("build-school", (researchers + 1) / 2),
            .. Enumerable.Range(0, researchers).SelectMany(_ => new[] { "enroll-student", "assign-researcher" }),
            "buy-tech-estrazione-1", "buy-tech-industria-1"];
    }
    private static readonly string[] CrewProducers = ["tree-feller", "sawmill", "stonecutter"];

    public static IReadOnlyList<string> BuildSteps(int extraMaterialCrews)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(extraMaterialCrews);
        var steps = new List<string>
            { "build-fisher", "staff-fisher", "build-depot", "staff-depot", "build-small-house" };
        for (var i = 0; i < extraMaterialCrews; i++)
            foreach (var id in CrewProducers) { steps.Add("build-" + id); steps.Add("staff-" + id); }
        steps.AddRange(["build-farm", "staff-farm", "build-well", "staff-well", "build-mill", "staff-mill",
            "build-bakery", "staff-bakery", "build-large-house"]);
        string[] chain = ["build-coal-mine", "staff-coal-mine", "build-gold-mine", "staff-gold-mine",
            "build-gold-smelter", "staff-gold-smelter", "build-mint"];
        steps.AddRange(chain);
        steps.AddRange(["staff-mint-team", "await-first-coins",
            // Coins have no consumer yet: stopping the crew keeps room to observe
            // both mints later instead of measuring a full coin store.
            "release-mint-team"]);
        steps.AddRange(chain);
        // Both crews start together, or the first would fill the coin store meanwhile.
        steps.AddRange(["staff-both-mint-teams", "await-two-mints"]);
        return steps;
    }

    public static IReadOnlyList<E4bCurveANaturalRun> RunAll(int? maxSeconds = null)
    {
        var cases = Enum.GetValues<E4bPaymentRegime>().SelectMany(regime =>
            (regime == E4bPaymentRegime.CurveAAtomic ? new[] { 1, 2, 4 } : [2]).SelectMany(researchers =>
                CrewCounts.Select(crews => (Regime: regime, Researchers: researchers, Crews: crews)))).ToArray();
        var runs = new E4bCurveANaturalRun[cases.Length];
        // Every campaign is independent and deterministic; order is fixed by index.
        Parallel.For(0, cases.Length, new ParallelOptions
            { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) },
            i => runs[i] = Run(cases[i].Regime, cases[i].Crews, cases[i].Researchers, maxSeconds));
        return runs;
    }

    public static E4bCurveANaturalRun Run(E4bPaymentRegime regime, int extraMaterialCrews,
        int researchers = 2, int? maxSeconds = null)
    {
        if (!Enum.IsDefined(regime)) throw new ArgumentOutOfRangeException(nameof(regime));
        if (maxSeconds is < 0) throw new ArgumentOutOfRangeException(nameof(maxSeconds));
        var horizon = Math.Min(DefaultHorizonSeconds, maxSeconds ?? DefaultHorizonSeconds);
        return new Campaign(new(regime, regime == E4bPaymentRegime.HistoricalAtomic
            ? V15EconomyRules.Historical() : V15EconomyRules.Active(), extraMaterialCrews, researchers,
            BuildSteps(extraMaterialCrews), ResearchSteps(researchers), ProductionTier.Base, false), horizon).Run();
    }

    /// <summary>One declared script. FillWarehouses buys every affordable missing warehouse
    /// in one decision instead of one per decision (RC108; RC107 results stay unchanged).</summary>
    internal sealed record CampaignPlan(E4bPaymentRegime Regime, V15EconomyRules Economy, int Crews,
        int Researchers, IReadOnlyList<string> Steps, IReadOnlyList<string> ResearchSteps,
        ProductionTier MintTier, bool FillWarehouses);

    internal static E4bCurveANaturalRun Run(CampaignPlan plan, int horizon) => new Campaign(plan, horizon).Run();

    private sealed class Campaign
    {
        private enum Wait { None, Materials, Population, Research, Observation }

        private readonly CampaignPlan _plan;
        private readonly E4bPaymentRegime _regime;
        private readonly int _crews;
        private readonly int _researchers;
        private readonly IReadOnlyList<string> _researchSteps;
        private readonly int _horizon;
        private readonly V15BenchmarkFixture _fixture;
        private readonly V15EconomyRules _prices;
        private readonly IReadOnlyList<string> _steps;
        private readonly List<E4bCurveANaturalEvent> _events = [];
        private V15FoodCampaignCheckpoint _state;
        private E4bV15FundingShadow? _funding;
        private ResourceBundle _paid = ResourceBundle.Empty;
        private int _elapsed, _step, _research, _installments, _mints, _warehousesAtFirstMint;
        private int _waitMaterials, _waitPopulation, _waitResearch, _saturated;
        private int? _extraction, _industry, _firstMint, _firstCoins, _secondMint, _twoMints;
        private string _lastWait = "";
        private bool _impossible;

        public Campaign(CampaignPlan plan, int horizon)
        {
            _plan = plan;
            _fixture = V15BenchmarkFixture.Create().With(plan.Economy);
            _regime = plan.Regime;
            _crews = plan.Crews;
            _researchers = plan.Researchers;
            _researchSteps = plan.ResearchSteps;
            _horizon = horizon;
            _steps = plan.Steps;
            _prices = plan.Economy;
            _state = _fixture.Start with { CrewMode = V15CrewMode.MintTen };
        }

        public E4bCurveANaturalRun Run()
        {
            while (true)
            {
                var wait = Decide();
                if (_impossible || _step == _steps.Count || _elapsed >= _horizon) break;
                var seconds = Math.Min(wait == Wait.Observation ? 1 : DecisionIntervalSeconds, _horizon - _elapsed);
                switch (wait)
                {
                    case Wait.Materials: _waitMaterials += seconds; break;
                    case Wait.Population: _waitPopulation += seconds; break;
                    case Wait.Research: _waitResearch += seconds; break;
                }
                Advance(seconds);
            }
            var city = _state.CityCampaign;
            return new(_regime.ToString(), _crews, _researchers, _horizon, _horizon < DefaultHorizonSeconds,
                _step == _steps.Count ? "pass" : _impossible ? "blocked" : "timeout",
                _step < _steps.Count ? _steps[_step] : "", _step == _steps.Count ? "" : _lastWait,
                _extraction, _industry, _firstMint, _firstCoins, _secondMint, _twoMints,
                Warehouses(), _warehousesAtFirstMint, Count("small-house"), Count("large-house"),
                city.Population, _paid["planks"].Units, _paid["stone"].Units, _installments,
                _waitMaterials, _waitPopulation, _waitResearch, _saturated, _events);
        }

        /// <summary>Performs every action currently affordable and returns why it stopped.</summary>
        private Wait Decide()
        {
            if (_funding is not null)
            {
                if (!Fund()) return Wait.Materials;
                _step++;
            }
            var session = Open();
            while (_research < _researchSteps.Count)
            {
                var action = _researchSteps[_research];
                var result = Try(session, action);
                if (result == Wait.None)
                {
                    if (action == "buy-tech-estrazione-1") _extraction = _elapsed;
                    if (action == "buy-tech-industria-1") _industry = _elapsed;
                    _research++;
                    continue;
                }
                // Research time runs in parallel with construction, but a school or a
                // student waiting for materials/people has priority over new buildings.
                // Before its prerequisites exist, construction must obviously continue.
                if (result is Wait.Materials or Wait.Population) return result;
                break;
            }
            while (_step < _steps.Count)
            {
                var action = _steps[_step];
                if (action.StartsWith("await-", StringComparison.Ordinal)) return Wait.Observation;
                if (IsMint(action) && _regime == E4bPaymentRegime.CurveAInstallments)
                {
                    // The laboratory escrow predates the research rule: enforce it here.
                    if (_research < _researchSteps.Count) { _lastWait = action + ": MissingResearch"; return Wait.Research; }
                    BeginFunding();
                    if (!Fund()) return Wait.Materials;
                    session = Open();
                    _step++;
                    continue;
                }
                var result = Try(session, action);
                if (result != Wait.None) return result;
                if (IsMint(action)) RecordMint();
                _step++;
            }
            return Wait.None;
        }

        private Wait Try(V15FoodIndustryCampaignSession session, string action)
        {
            var attempt = Execute(session, action);
            if (attempt.Success)
            {
                Commit(session, action, attempt.Cost);
                return Wait.None;
            }
            _lastWait = action + ": " + attempt.Failure;
            switch (attempt.Failure)
            {
                case "InsufficientResources":
                    // A price above the store can never be saved up: expand it first.
                    while (!_impossible && !Capacity().Covers(attempt.Cost) &&
                        BuildSupport(session, WarehouseFor(attempt.Cost)) && _plan.FillWarehouses) { }
                    return Wait.Materials;
                case "InsufficientPencils":
                    if (session.CraftPencils(1) == PencilCraftFailure.None)
                        Commit(session, "support-pencils", V14SchoolSupplies.Inputs(1));
                    return Wait.Materials;
                case "InsufficientFood":
                    return Wait.Materials;
                case "InsufficientPopulation":
                    if (_state.CityCampaign.Population >= Housing())
                        // Large houses fill only while bread is served: without a baker they stay empty.
                        BuildSupport(session, Staffed("bakery") ? "large-house" : "small-house");
                    return Wait.Population;
                case "MissingResearch" or "InsufficientResearchPoints" or "MissingPrerequisite" or
                    "InsufficientQualifiedResearchers":
                    return Wait.Research;
                default:
                    throw new InvalidOperationException($"Unexpected policy failure: {_lastWait}.");
            }
        }

        private bool BuildSupport(V15FoodIndustryCampaignSession session, string id)
        {
            var built = session.BuildCityBuilding(id, 1);
            if (built.Succeeded) { Commit(session, "support-" + id, built.Cost); return true; }
            if (built.Failure != V14CivicConstructionFailure.InsufficientResources)
                throw new InvalidOperationException($"Unexpected support failure: {id} {built.Failure}.");
            if (!Capacity().Covers(built.Cost))
            {
                _lastWait = $"{id}: price exceeds storage";
                if (V15WarehouseTiers.IsWarehouse(id)) _impossible = true;
                else BuildSupport(session, WarehouseFor(built.Cost));
            }
            return false;
        }

        private V15IndustrialProgressionBenchmark.Attempt Execute(
            V15FoodIndustryCampaignSession session, string action)
        {
            foreach (var id in CrewProducers)
            {
                if (action == "build-" + id)
                {
                    var built = session.BuildCityProducer(id, ProductionTier.Base, 1);
                    return new(built.Succeeded, false, built.Failure.ToString(), built.Cost);
                }
                if (action == "staff-" + id) return Staff(session.AssignCityProducerWorkers(id, ProductionTier.Base, 1));
            }
            if (action.StartsWith("buy-tech-", StringComparison.Ordinal) &&
                action is not ("buy-tech-estrazione-1" or "buy-tech-industria-1"))
            {
                var bought = session.BuyTechnology(action["buy-tech-".Length..]).ToString();
                return new(bought == "None", false, bought, ResourceBundle.Empty);
            }
            if (action.Split('@') is [var verb, var tierName])
            {
                var tier = Enum.Parse<ProductionTier>(tierName);
                var modules = tier switch { ProductionTier.Large => 3, ProductionTier.Advanced => 10, _ => 1 };
                var family = verb[(verb.IndexOf('-') + 1)..];
                if (verb.StartsWith("staff-", StringComparison.Ordinal))
                    return Staff(session.AssignCityProducerWorkers(family, tier,
                        modules * V15CrewRules.CrewSize(_state.CrewMode, family)));
                var built = session.BuildCityProducer(family, tier, 1);
                return new(built.Succeeded, false, built.Failure.ToString(), built.Cost);
            }
            if (action == "staff-both-mint-teams")
                return Staff(session.AssignCityProducerWorkers("mint", ProductionTier.Base, 2 * V15CrewRules.MintCrewSize));
            return action == "release-mint-team"
                ? Staff(session.ReleaseCityProducerWorkers("mint", ProductionTier.Base, V15CrewRules.MintCrewSize))
                : V15IndustrialProgressionBenchmark.Execute(session, _fixture.School, action);

            static V15IndustrialProgressionBenchmark.Attempt Staff(V14TierActionFailure failure) =>
                new(failure == V14TierActionFailure.None, false, failure.ToString(), ResourceBundle.Empty);
        }

        private void Commit(V15FoodIndustryCampaignSession session, string action, ResourceBundle cost)
        {
            _state = session.Snapshot();
            _paid += cost;
            _events.Add(new(_elapsed, action, cost));
        }

        private void RecordMint()
        {
            _mints++;
            if (_mints == 1)
            {
                _firstMint = _elapsed;
                _warehousesAtFirstMint = Warehouses();
            }
            else _secondMint = _elapsed;
        }

        private void BeginFunding()
        {
            var opened = E4bV15FundingShadow.Open(_prices.Baseline, _fixture.School,
                _fixture.Technologies, _fixture.Depot, _state);
            if (!opened.TryBeginMint(_plan.MintTier, opened.Revision, out var begun))
                throw new InvalidOperationException("The mint escrow could not be opened.");
            _funding = begun;
        }

        /// <summary>Pays whatever the city owns; true once the mint has been completed.</summary>
        private bool Fund()
        {
            var funding = _funding!;
            var stock = funding.Campaign.CityCampaign.Resources;
            var payment = ResourceBundle.FromAmounts(funding.Funding.Outstanding.Amounts
                .Select(p => KeyValuePair.Create(p.Key, ResourceAmount.FromMilliunits(
                    Math.Min(p.Value.Milliunits, stock[p.Key].Milliunits))))
                .Where(p => p.Value.Milliunits > 0));
            if (!payment.Equals(ResourceBundle.Empty))
            {
                if (!funding.TryDeposit(payment, funding.Revision, out var paid))
                    throw new InvalidOperationException("A covered instalment was rejected.");
                funding = paid;
                _installments++;
                _paid += payment;
                _events.Add(new(_elapsed, "instalment-mint", payment));
            }
            if (funding.Readiness() == E4bV15FundingReadiness.ReadyForFutureAtomicCommit)
            {
                if (!funding.TryCompleteMint(funding.Revision, out var completed))
                    throw new InvalidOperationException("A fully paid mint was not completed.");
                _state = completed.Campaign;
                _funding = null;
                _events.Add(new(_elapsed, "build-mint", ResourceBundle.Empty));
                RecordMint();
                return true;
            }
            _funding = funding;
            _state = funding.Campaign;
            _lastWait = "instalment-mint: " + funding.Readiness();
            return false;
        }

        private void Advance(int seconds)
        {
            var resources = _state.CityCampaign.Resources;
            var capacity = Capacity();
            if (resources["planks"].Equals(capacity["planks"]) || resources["stone"].Equals(capacity["stone"]))
                _saturated += seconds;
            if (_funding is not null)
            {
                for (var i = 0; i < seconds; i++)
                {
                    if (!_funding.TryAdvanceClock(_fixture.Meat, _fixture.Crops, _funding.Revision, out var next))
                        throw new InvalidOperationException("The escrow clock rejected a natural second.");
                    _funding = next;
                }
                _state = _funding.Campaign;
                _elapsed += seconds;
                return;
            }
            var plan = V15UnifiedCampaignClock.Plan(_state, _prices.Baseline, _fixture.School,
                _fixture.Technologies, _prices.Food, _fixture.Meat, _fixture.Crops, _fixture.Depot,
                TimeSpan.FromSeconds(seconds));
            if (plan.SecondsAdvanced != seconds ||
                seconds == 1 && !V15StockAuditor.ReconcileSecond(_state, plan).Balanced)
                throw new InvalidOperationException("The natural clock did not advance or reconcile.");
            _state = plan.Next;
            _elapsed += seconds;
            if (_step >= _steps.Count || seconds != 1) return;
            var coins = plan.FirstSecondProduction["coins"].Units;
            if (_steps[_step] == "await-first-coins" && coins >= 3m) { _firstCoins = _elapsed; _step++; }
            else if (_steps[_step] == "await-two-mints" && coins >= 6m) { _twoMints = _elapsed; _step++; }
            else if (_steps[_step] == FullOutput && coins >= 3m * (_plan.MintTier switch
                { ProductionTier.Large => 3, ProductionTier.Advanced => 10, _ => 1 }))
            { _firstCoins = _elapsed; _step++; }
            else _lastWait = _steps[_step] + ": no full output yet";
        }

        private static bool IsMint(string action) => action.Split('@')[0] == "build-mint";
        private V15FoodIndustryCampaignSession Open() => new(_state, _prices.Baseline, _fixture.School,
            _fixture.Technologies, _fixture.Depot, _prices.Food, _prices.Construction);

        private ResourceBundle Capacity() => V15CityStorage.Calculate(_prices.Baseline, _state.CityCampaign);
        private int Count(string id) => _state.CityCampaign.OtherBuildings.Single(b => b.BuildingId == id).Count;
        private int Warehouses() => _state.CityCampaign.OtherBuildings
            .Where(b => V15WarehouseTiers.IsWarehouse(b.BuildingId)).Sum(b => b.Count);

        /// <summary>The smallest unlocked warehouse that covers the shortage, or the largest one
        /// the present store can pay for.</summary>
        private string WarehouseFor(ResourceBundle price)
        {
            var capacity = Capacity();
            var shortage = price.Amounts.Max(p => p.Value.Milliunits - capacity[p.Key].Milliunits);
            var city = _state.CityCampaign;
            var options = _prices.Baseline.Catalog.Buildings.Where(b => V15WarehouseTiers.IsWarehouse(b.Id) &&
                    V15WarehouseTiers.IsUnlocked(b.Id, city.UnlockedTechnologyIds) &&
                    capacity.Covers(ProgressiveConstructionPricing.QuoteNewBuildings(b.Cost, 1m,
                        _prices.Construction.Tiers.GrowthFactor, V15WarehouseTiers.Acquired(city.PurchaseCounters, b.Id), 1)))
                .OrderBy(b => b.StoragePerBuilding!["planks"].Milliunits).ToArray();
            return options.Length == 0 ? V15WarehouseTiers.BaseId
                : (options.FirstOrDefault(b => b.StoragePerBuilding!["planks"].Milliunits >= shortage) ?? options[^1]).Id;
        }

        private bool Staffed(string family) => _state.CityCampaign.ProductiveFamilies
            .Any(f => f.FamilyId == family && f.Base.AssignedWorkers > 0);
        private long Housing() => _state.CityCampaign.OtherBuildings.Sum(b =>
            (long)b.Count * _prices.Baseline.Catalog.BuildingsById[b.BuildingId].HousingPerBuilding);
    }

    public static string ToCsv(IEnumerable<E4bCurveANaturalRun> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var csv = new StringBuilder("regime,extra_crews,researchers,outcome,diagnostic,pending,extraction_s,industry_s,first_mint_s,first_coins_s,second_mint_s,two_mints_running_s,warehouses,warehouses_at_first_mint,small_houses,large_houses,population,planks_paid,stone_paid,installments,wait_materials_s,wait_population_s,wait_research_s,saturated_s\n");
        foreach (var r in runs)
            csv.AppendLine(string.Join(",", r.RegimeId, N(r.ExtraMaterialCrews), N(r.Researchers), r.Outcome,
                r.Diagnostic ? "true" : "false", r.PendingAction, N(r.ExtractionResearchSeconds), N(r.IndustryResearchSeconds),
                N(r.FirstMintBuiltSeconds), N(r.FirstCoinsSeconds), N(r.SecondMintBuiltSeconds),
                N(r.TwoMintsRunningSeconds), N(r.Warehouses), N(r.WarehousesAtFirstMint), N(r.SmallHouses),
                N(r.LargeHouses), N(r.Population), N(r.PlanksPaid), N(r.StonePaid), N(r.InstallmentsPaid),
                N(r.WaitingMaterialsSeconds), N(r.WaitingPopulationSeconds), N(r.WaitingResearchSeconds),
                N(r.SaturatedSeconds)));
        return csv.ToString();
    }

    private static string N(IFormattable? value) => value?.ToString(null, CultureInfo.InvariantCulture) ?? "";
}
