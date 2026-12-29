using System.Globalization;
using System.Text;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Content;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using SimRisorse.Core.Sessions;

namespace SimRisorse.Application.Benchmarks;

public enum E4bPaymentRegime
{
    /// <summary>Live prices, one payment per building.</summary>
    CurrentAtomic,
    /// <summary>Curve A everywhere, one payment per building.</summary>
    CurveAAtomic,
    /// <summary>Curve A everywhere; only the mints are funded through the RC94-RC98 escrow.</summary>
    CurveAInstallments
}

public sealed record E4bCurveANaturalEvent(int ElapsedSeconds, string Action, ResourceBundle Paid);

public sealed record E4bCurveANaturalRun(string RegimeId, int ExtraMaterialCrews,
    int HorizonSeconds, bool Diagnostic, string Outcome, string PendingAction, string LastWait,
    int? ExtractionResearchSeconds, int? FirstMintBuiltSeconds, int? FirstCoinsSeconds,
    int? SecondMintBuiltSeconds, int? TwoMintsRunningSeconds,
    int Warehouses, int WarehousesAtFirstMint, int SmallHouses, int LargeHouses, int Population,
    decimal PlanksPaid, decimal StonePaid, int InstallmentsPaid,
    int WaitingMaterialsSeconds, int WaitingPopulationSeconds, int WaitingResearchSeconds,
    int SaturatedSeconds, IReadOnlyList<E4bCurveANaturalEvent> Events);

/// <summary>
/// RC106/P2: unfunded v15 campaigns that really PAY Curve A, up to two running
/// ten-worker mints. Nothing is granted and no player save, desktop default or live
/// price is involved. The policy is one declared script: a timeout is not a softlock
/// and a completion time is not an optimum.
/// </summary>
public static class E4bCurveANaturalBenchmark
{
    public const string Version = "e4b-curve-a-natural-1";
    public const int DefaultHorizonSeconds = 57600;
    public const int DecisionIntervalSeconds = 60;
    public static IReadOnlyList<int> CrewCounts { get; } = [0, 1, 2, 4, 8];

    private static readonly string[] Research =
        ["build-school", "enroll-student", "assign-researcher", "buy-tech-estrazione-1", "buy-tech-industria-1"];
    private static readonly string[] CrewProducers = ["tree-feller", "sawmill", "stonecutter"];

    /// <summary>The session inputs for one price list. Recipes, storage, housing,
    /// prerequisites and the starting checkpoint are identical in both.</summary>
    public sealed record PriceList(string Id, GameScenario Baseline,
        FoodIndustryConstructionCatalog Food, V15ConstructionPricing Pricing);

    public static PriceList CurrentPrices(V15BenchmarkFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(fixture);
        return new("current", fixture.Baseline, FoodIndustryConstructionCatalog.Candidate,
            V15ConstructionPricing.Current);
    }

    public static PriceList CurveAPrices(V15BenchmarkFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(fixture);
        var study = new E4bEconomicCurveStudy();
        var curve = E4bEconomicCurveStudy.Curves.Single(c => c.Id == "A");
        var source = fixture.Baseline;
        // The validator pins the catalog version, so the version string stays the
        // same: PriceList.Id is what identifies these prices in every report.
        var catalog = new GameCatalog(source.Catalog.RulesVersion, source.Catalog.Resources,
            source.Catalog.Buildings.Select(b => b.IsScenarioFixed || b.Id == V15LegacyProducerAdapter.RetiredFamilyId
                ? b : b with { Cost = study.EntryCost(curve, b.Id) }));
        var baseline = new GameScenario(source.Id, catalog, source.Population, source.Capacity,
            source.InitialResources, source.InitialBuildings, source.PopulationRules, source.MilitaryRules);
        var food = new FoodIndustryConstructionCatalog(FoodIndustryConstructionCatalog.Candidate.Sites
            .Select(s => s with { BaseCost = study.EntryCost(curve, s.Id) }), curve.CopyGrowth);
        var school = V15ConstructionPricing.Current.School;
        return new("curve-A", baseline, food, new V15ConstructionPricing(
            new V14TierConstructionRules(curve.CopyGrowth, curve.LargeMultiplier, curve.AdvancedMultiplier),
            new V14SchoolConstructionRules(study.EntryCost(curve, "school"), curve.CopyGrowth, school.Prerequisites)));
    }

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
        steps.AddRange(["staff-mint-team", "staff-mint-team", "await-two-mints"]);
        return steps;
    }

    public static IReadOnlyList<E4bCurveANaturalRun> RunAll(int? maxSeconds = null)
    {
        var cases = Enum.GetValues<E4bPaymentRegime>()
            .SelectMany(r => CrewCounts.Select(c => (Regime: r, Crews: c))).ToArray();
        var runs = new E4bCurveANaturalRun[cases.Length];
        // Every campaign is independent and deterministic; order is fixed by index.
        Parallel.For(0, cases.Length, new ParallelOptions
            { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) },
            i => runs[i] = Run(cases[i].Regime, cases[i].Crews, maxSeconds));
        return runs;
    }

    public static E4bCurveANaturalRun Run(E4bPaymentRegime regime, int extraMaterialCrews,
        int? maxSeconds = null)
    {
        if (!Enum.IsDefined(regime)) throw new ArgumentOutOfRangeException(nameof(regime));
        if (maxSeconds is < 0) throw new ArgumentOutOfRangeException(nameof(maxSeconds));
        var horizon = Math.Min(DefaultHorizonSeconds, maxSeconds ?? DefaultHorizonSeconds);
        return new Campaign(regime, extraMaterialCrews, horizon).Run();
    }

    private sealed class Campaign
    {
        private enum Wait { None, Materials, Population, Research, Observation }

        private readonly E4bPaymentRegime _regime;
        private readonly int _crews;
        private readonly int _horizon;
        private readonly V15BenchmarkFixture _fixture = V15BenchmarkFixture.Create();
        private readonly PriceList _prices;
        private readonly IReadOnlyList<string> _steps;
        private readonly List<E4bCurveANaturalEvent> _events = [];
        private V15FoodCampaignCheckpoint _state;
        private E4bV15FundingShadow? _funding;
        private ResourceBundle _paid = ResourceBundle.Empty;
        private int _elapsed, _step, _research, _installments, _mints, _warehousesAtFirstMint;
        private int _waitMaterials, _waitPopulation, _waitResearch, _saturated;
        private int? _extraction, _firstMint, _firstCoins, _secondMint, _twoMints;
        private string _lastWait = "";
        private bool _impossible;

        public Campaign(E4bPaymentRegime regime, int crews, int horizon)
        {
            _regime = regime;
            _crews = crews;
            _horizon = horizon;
            _steps = BuildSteps(crews);
            _prices = regime == E4bPaymentRegime.CurrentAtomic
                ? CurrentPrices(_fixture) : CurveAPrices(_fixture);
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
            return new(_regime.ToString(), _crews, _horizon, _horizon < DefaultHorizonSeconds,
                _step == _steps.Count ? "pass" : _impossible ? "blocked" : "timeout",
                _step < _steps.Count ? _steps[_step] : "", _step == _steps.Count ? "" : _lastWait,
                _extraction, _firstMint, _firstCoins, _secondMint, _twoMints,
                Count("warehouse"), _warehousesAtFirstMint, Count("small-house"), Count("large-house"),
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
            while (_research < Research.Length)
            {
                var action = Research[_research];
                var result = Try(session, action);
                if (result == Wait.None)
                {
                    if (action == "buy-tech-estrazione-1") _extraction = _elapsed;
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
                if (action == "build-mint" && _regime == E4bPaymentRegime.CurveAInstallments)
                {
                    BeginFunding();
                    if (!Fund()) return Wait.Materials;
                    session = Open();
                    _step++;
                    continue;
                }
                var result = Try(session, action);
                if (result != Wait.None) return result;
                if (action == "build-mint") RecordMint();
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
                    if (!Capacity().Covers(attempt.Cost)) BuildSupport(session, "warehouse");
                    return Wait.Materials;
                case "InsufficientPencils" or "InsufficientFood":
                    return Wait.Materials;
                case "InsufficientPopulation":
                    if (_state.CityCampaign.Population >= Housing())
                        BuildSupport(session, Owned("bakery") ? "large-house" : "small-house");
                    return Wait.Population;
                case "MissingResearch" or "InsufficientResearchPoints" or "MissingPrerequisite" or
                    "InsufficientQualifiedResearchers":
                    return Wait.Research;
                default:
                    throw new InvalidOperationException($"Unexpected policy failure: {_lastWait}.");
            }
        }

        private void BuildSupport(V15FoodIndustryCampaignSession session, string id)
        {
            var built = session.BuildCityBuilding(id, 1);
            if (built.Succeeded) Commit(session, "support-" + id, built.Cost);
            else if (built.Failure != V14CivicConstructionFailure.InsufficientResources)
                throw new InvalidOperationException($"Unexpected support failure: {id} {built.Failure}.");
            else if (!Capacity().Covers(built.Cost))
            {
                _lastWait = $"{id}: price exceeds storage";
                if (id == "warehouse") _impossible = true;
                else BuildSupport(session, "warehouse");
            }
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
                _warehousesAtFirstMint = Count("warehouse");
            }
            else _secondMint = _elapsed;
        }

        private void BeginFunding()
        {
            var opened = E4bV15FundingShadow.Open(_prices.Baseline, _fixture.School,
                _fixture.Technologies, _fixture.Depot, _state);
            if (!opened.TryBeginMint(ProductionTier.Base, opened.Revision, out var begun))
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
            else _lastWait = _steps[_step] + ": no full output yet";
        }

        private V15FoodIndustryCampaignSession Open() => new(_state, _prices.Baseline, _fixture.School,
            _fixture.Technologies, _fixture.Depot, _prices.Food, _prices.Pricing);

        private ResourceBundle Capacity() => V15CityStorage.Calculate(_prices.Baseline, _state.CityCampaign);
        private int Count(string id) => _state.CityCampaign.OtherBuildings.Single(b => b.BuildingId == id).Count;
        private bool Owned(string family) => _state.CityCampaign.ProductiveFamilies
            .Any(f => f.FamilyId == family && f.Base.Buildings > 0);
        private long Housing() => _state.CityCampaign.OtherBuildings.Sum(b =>
            (long)b.Count * _prices.Baseline.Catalog.BuildingsById[b.BuildingId].HousingPerBuilding);
    }

    public static string ToCsv(IEnumerable<E4bCurveANaturalRun> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var csv = new StringBuilder("regime,extra_crews,outcome,diagnostic,pending,extraction_s,first_mint_s,first_coins_s,second_mint_s,two_mints_running_s,warehouses,warehouses_at_first_mint,small_houses,large_houses,population,planks_paid,stone_paid,installments,wait_materials_s,wait_population_s,wait_research_s,saturated_s\n");
        foreach (var r in runs)
            csv.AppendLine(string.Join(",", r.RegimeId, N(r.ExtraMaterialCrews), r.Outcome,
                r.Diagnostic ? "true" : "false", r.PendingAction, N(r.ExtractionResearchSeconds),
                N(r.FirstMintBuiltSeconds), N(r.FirstCoinsSeconds), N(r.SecondMintBuiltSeconds),
                N(r.TwoMintsRunningSeconds), N(r.Warehouses), N(r.WarehousesAtFirstMint), N(r.SmallHouses),
                N(r.LargeHouses), N(r.Population), N(r.PlanksPaid), N(r.StonePaid), N(r.InstallmentsPaid),
                N(r.WaitingMaterialsSeconds), N(r.WaitingPopulationSeconds), N(r.WaitingResearchSeconds),
                N(r.SaturatedSeconds)));
        return csv.ToString();
    }

    private static string N(IFormattable? value) => value?.ToString(null, CultureInfo.InvariantCulture) ?? "";
}
