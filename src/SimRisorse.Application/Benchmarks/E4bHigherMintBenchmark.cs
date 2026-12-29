using System.Globalization;
using System.Text;
using SimRisorse.Application.Scenarios;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Content;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using SimRisorse.Core.Research;
using SimRisorse.Core.Sessions;
using Natural = SimRisorse.Application.Benchmarks.E4bCurveANaturalBenchmark;

namespace SimRisorse.Application.Benchmarks;

public enum E4bStorageOption
{
    /// <summary>The playable v15: one payment, 500-unit warehouses.</summary>
    Atomic,
    /// <summary>Only the mint is paid through the laboratory escrow.</summary>
    Installments,
    /// <summary>HYPOTHETICAL: warehouses of the same tier as the mint, at the ordinary
    /// tier multipliers (x2.6 for 3x storage, x6.5 for 10x) and without research.</summary>
    HigherWarehouses,
    /// <summary>HYPOTHETICAL: as above, but Logistica I (and II for the Advanced tier) must be
    /// bought first. Pessimistic: no other warehouse is built in the meantime.</summary>
    ResearchedWarehouses
}

public sealed record E4bHigherMintRun(ProductionTier MintTier, E4bStorageOption Option,
    ProductionTier ChainTier, decimal WarehousePlanks, E4bCurveANaturalRun Campaign);

/// <summary>
/// RC108: unfunded campaigns up to ONE Large or Advanced mint, bought directly and
/// running at full output, with the playable rules. Mines and smelters provide exactly
/// the flow the mint consumes. Scripts, not optima; nothing here is playable.
/// </summary>
public static class E4bHigherMintBenchmark
{
    public const string Version = "e4b-higher-mint-1";
    public const int HorizonSeconds = 172800;
    public const int Researchers = 2;
    public static IReadOnlyList<int> CrewCounts { get; } = [4, 8, 16];

    private static int Modules(ProductionTier tier) => tier switch
        { ProductionTier.Large => 3, ProductionTier.Advanced => 10, _ => 1 };

    /// <summary>The same number of modules bought with one tier; ten modules need three Large and one Base.</summary>
    private static IEnumerable<ProductionTier> Split(int modules, ProductionTier tier) =>
        Enumerable.Repeat(tier, modules / Modules(tier))
            .Concat(Enumerable.Repeat(ProductionTier.Base, modules % Modules(tier)));

    public static IReadOnlyList<string> BuildSteps(ProductionTier mint, ProductionTier chain, int crews)
    {
        Validate(mint, chain);
        var modules = Modules(mint);
        // The Base script up to the first large house, then the higher chain.
        var steps = Natural.BuildSteps(crews).TakeWhile(s => s != "build-coal-mine").ToList();
        if (mint == ProductionTier.Advanced)
            // One fisher, depot and farm feed about one hundred residents.
            steps.AddRange(["build-fisher", "staff-fisher", "build-depot", "staff-depot", "build-farm", "staff-farm"]);
        foreach (var family in new[] { "coal-mine", "gold-mine", "gold-smelter" })
            foreach (var tier in Split(modules, chain))
                steps.AddRange([$"build-{family}@{tier}", $"staff-{family}@{tier}"]);
        // People arrive while the mint is being paid: provide their houses first.
        var workers = 3 * (crews + 1) + 6 + (modules == 10 ? 3 : 0) + 3 * modules +
            V15CrewRules.MintCrewSize * modules + Researchers;
        steps.AddRange(Enumerable.Repeat("build-large-house", Math.Max(0, (workers - 48 + 31) / 32)));
        steps.AddRange([$"build-mint@{mint}", $"staff-mint@{mint}", Natural.FullOutput]);
        return steps;
    }

    public static IReadOnlyList<string> ResearchSteps(ProductionTier mint, ProductionTier chain,
        E4bStorageOption option = E4bStorageOption.Atomic)
    {
        Validate(mint, chain);
        var steps = Natural.ResearchSteps(Researchers).ToList();
        if (option == E4bStorageOption.ResearchedWarehouses)
        {
            steps.Add("buy-tech-lavorazioni-1");
            if (mint == ProductionTier.Advanced) steps.Add("buy-tech-lavorazioni-2");
        }
        if (mint == ProductionTier.Advanced) steps.Add("buy-tech-industria-2");
        if (chain == ProductionTier.Advanced) steps.Add("buy-tech-estrazione-2");
        return steps;
    }

    public static V15EconomyRules Economy(E4bStorageOption option, ProductionTier mint)
    {
        var active = V15EconomyRules.Active();
        if (option is E4bStorageOption.Atomic or E4bStorageOption.Installments) return active;
        var multiplier = mint == ProductionTier.Large
            ? active.Construction.Tiers.LargeMultiplier : active.Construction.Tiers.AdvancedMultiplier;
        var source = active.Baseline;
        var catalog = new GameCatalog(source.Catalog.RulesVersion, source.Catalog.Resources,
            source.Catalog.Buildings.Select(b => b.Id != "warehouse" ? b : b with
            {
                Cost = ResourceBundle.FromAmounts(b.Cost.Amounts.Select(p =>
                    KeyValuePair.Create(p.Key, ResourceAmount.FromUnits(p.Value.Units * multiplier)))),
                StoragePerBuilding = b.StoragePerBuilding!.Scale(Modules(mint))
            }));
        return active with
        {
            Id = "hypothetical-higher-warehouses",
            Baseline = new GameScenario(source.Id, catalog, source.Population, source.Capacity,
                source.InitialResources, source.InitialBuildings, source.PopulationRules, source.MilitaryRules)
        };
    }

    public static E4bHigherMintRun Run(ProductionTier mint, E4bStorageOption option,
        ProductionTier chain, int crews, int? maxSeconds = null)
    {
        if (!Enum.IsDefined(option)) throw new ArgumentOutOfRangeException(nameof(option));
        ArgumentOutOfRangeException.ThrowIfNegative(crews);
        if (maxSeconds is < 0) throw new ArgumentOutOfRangeException(nameof(maxSeconds));
        var run = Natural.Run(new Natural.CampaignPlan(
            option == E4bStorageOption.Installments ? E4bPaymentRegime.CurveAInstallments : E4bPaymentRegime.CurveAAtomic,
            Economy(option, mint), crews, Researchers, BuildSteps(mint, chain, crews),
            ResearchSteps(mint, chain, option), mint, true,
            option == E4bStorageOption.ResearchedWarehouses ? LogisticsTree() : null,
            option != E4bStorageOption.ResearchedWarehouses ? null
                : mint == ProductionTier.Large ? "lavorazioni-1" : "lavorazioni-2"), Math.Min(HorizonSeconds, maxSeconds ?? HorizonSeconds));
        return new(mint, option, chain, run.Events.Where(e => e.Action == "support-warehouse")
            .Sum(e => e.Paid["planks"].Units), run);
    }

    public static IReadOnlyList<E4bHigherMintRun> RunAll(int? maxSeconds = null)
    {
        var cases = new[] { ProductionTier.Large, ProductionTier.Advanced }.SelectMany(mint =>
            Enum.GetValues<E4bStorageOption>().SelectMany(option =>
                Enum.GetValues<ProductionTier>().Where(chain => Modules(chain) <= Modules(mint)).SelectMany(chain =>
                    CrewCounts.Select(crews => (mint, option, chain, crews))))).ToArray();
        var runs = new E4bHigherMintRun[cases.Length];
        Parallel.For(0, cases.Length, new ParallelOptions
            { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) },
            i => runs[i] = Run(cases[i].mint, cases[i].option, cases[i].chain, cases[i].crews, maxSeconds));
        return runs;
    }

    public static string ToCsv(IEnumerable<E4bHigherMintRun> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var csv = new StringBuilder("mint_tier,option,chain_tier,extra_crews,outcome,pending,last_wait,mint_built_s,full_output_s,warehouses,warehouse_planks,planks_paid,stone_paid,installments,population,large_houses,wait_materials_s,wait_population_s,wait_research_s,saturated_s\n");
        foreach (var r in runs)
        {
            var c = r.Campaign;
            csv.AppendLine(string.Join(",", r.MintTier, r.Option, r.ChainTier, N(c.ExtraMaterialCrews), c.Outcome,
                c.PendingAction, c.LastWait.Replace(',', ' '), N(c.FirstMintBuiltSeconds), N(c.FirstCoinsSeconds),
                N(c.Warehouses), N(r.WarehousePlanks), N(c.PlanksPaid), N(c.StonePaid), N(c.InstallmentsPaid),
                N(c.Population), N(c.LargeHouses), N(c.WaitingMaterialsSeconds), N(c.WaitingPopulationSeconds),
                N(c.WaitingResearchSeconds), N(c.SaturatedSeconds)));
        }
        return csv.ToString();
    }

    /// <summary>The live tree rejects technologies without an implemented effect, and Logistica has
    /// none yet. Lavorazioni I/II stand in for it at the Logistica prices: these campaigns never
    /// build a higher tier of their families, so buying them gives no other advantage.</summary>
    private static TechnologyCatalog LogisticsTree() => new(TechnologyCatalog.ProposedTierTree.Technologies.Select(t =>
        !t.Id.StartsWith("lavorazioni-", StringComparison.Ordinal) ? t : new TechnologyDefinition(t.Id, t.Name,
            TechnologyCatalog.ProposedTierTree.Technologies.Single(l =>
                l.Id == t.Id.Replace("lavorazioni", "logistica", StringComparison.Ordinal)).Cost, true, t.Prerequisites, t.RequiredBuildings, t.UnlockedFamilies)));

    private static void Validate(ProductionTier mint, ProductionTier chain)
    {
        if (mint is not (ProductionTier.Large or ProductionTier.Advanced))
            throw new ArgumentOutOfRangeException(nameof(mint));
        if (!Enum.IsDefined(chain) || Modules(chain) > Modules(mint))
            throw new ArgumentOutOfRangeException(nameof(chain));
    }

    private static string N(IFormattable? value) => value?.ToString(null, CultureInfo.InvariantCulture) ?? "";
}
