using SimRisorse.Core.Content;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using SimRisorse.Core.Research;
using SimRisorse.Core.Sessions;

namespace SimRisorse.Application.Scenarios;

/// <summary>
/// The complete economic rules of a v15 campaign. Session, quotations and texts must
/// all use the same instance. Prices are not stored in saves: a loaded campaign keeps
/// its stock, buildings and counters and pays the active prices from then on.
/// </summary>
public sealed record V15EconomyRules(string Id, GameScenario Baseline,
    FoodIndustryConstructionCatalog Food, V15ConstructionRules Construction, TechnologyCatalog Technologies)
{
    public const decimal CurveACopyGrowth = 1.08m;

    /// <summary>Prices before RC107, for the published benchmarks only.</summary>
    public static V15EconomyRules Historical() => new("historical-v15", CivilGrowthScenario.Create(),
        FoodIndustryConstructionCatalog.Candidate, V15ConstructionRules.Historical, TechnologyCatalog.ProposedTierTree);

    /// <summary>Approved by the user on 29/12/2026 (ADR 0118): Curve A for every
    /// building, and Industria I required by the Base mint. ADR 0120 adds the Large and
    /// Advanced warehouses, unlocked by Logistica I and II. This is the playable v15.</summary>
    public static V15EconomyRules Active()
    {
        var source = CivilGrowthScenario.Create();
        var old = V15ConstructionRules.Historical;
        // The save validator pins the catalog version: entry prices change, but recipes,
        // storage, housing, prerequisites and the save format do not.
        var catalog = new GameCatalog(source.Catalog.RulesVersion, source.Catalog.Resources,
            [.. source.Catalog.Buildings.Select(b => b with { Cost = CurveA(b.Id, b.Cost) }),
                .. V15WarehouseTiers.Define(source.Catalog.BuildingsById[V15WarehouseTiers.BaseId],
                    old.Tiers.LargeMultiplier, old.Tiers.AdvancedMultiplier)]);
        var baseline = new GameScenario(source.Id, catalog, source.Population, source.Capacity,
            source.InitialResources, source.InitialBuildings, source.PopulationRules, source.MilitaryRules);
        var food = new FoodIndustryConstructionCatalog(FoodIndustryConstructionCatalog.Candidate.Sites
            .Select(s => s with { BaseCost = CurveA(s.Id, s.BaseCost) }), CurveACopyGrowth);
        return new("curve-a-2", baseline, food, new V15ConstructionRules(
            new V14TierConstructionRules(CurveACopyGrowth, old.Tiers.LargeMultiplier, old.Tiers.AdvancedMultiplier),
            new V14SchoolConstructionRules(CurveA("school", old.School.Cost), CurveACopyGrowth, old.School.Prerequisites),
            [V15CrewRules.MintId]), ActiveTechnologies());
    }

    /// <summary>The shared tree, with the two logistics entries now implemented in the v15 only.</summary>
    private static TechnologyCatalog ActiveTechnologies() => new(TechnologyCatalog.ProposedTierTree.Technologies
        .Select(t => !V15WarehouseTiers.TechnologyEffects.TryGetValue(t.Id, out var building) ? t :
            new TechnologyDefinition(t.Id, t.Name, t.Cost, true, t.Prerequisites, t.RequiredBuildings, [building])));

    /// <summary>Entry prices double at every epoch of the production chain.</summary>
    private static ResourceBundle CurveA(string id, ResourceBundle cost) => cost.Scale(id switch
    {
        "mint" or "forge" => 16,
        "gold-smelter" or "iron-smelter" => 8,
        "coal-mine" or "iron-mine" or "gold-mine" => 4,
        "mill" or "bakery" or "large-house" or "school" or
            "stable" or "hunter" or "butcher" or "garden" or "orchard" or "food-depot" => 2,
        _ => 1
    });
}
