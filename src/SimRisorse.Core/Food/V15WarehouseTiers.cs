using System.Collections.Immutable;
using SimRisorse.Core.Content;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Sessions;

namespace SimRisorse.Core.Food;

/// <summary>
/// RC109: Large and Advanced warehouses of the v15. They are ordinary civic buildings,
/// without staff, stored in the existing generation-6 rows. The three tiers share one
/// progressive price: buying any of them makes the next one dearer, as for producers.
/// Catalogs without them (v14 and the published benchmarks) are unaffected.
/// </summary>
public static class V15WarehouseTiers
{
    public const string BaseId = "warehouse";
    public const string LargeId = "warehouse-large";
    public const string AdvancedId = "warehouse-advanced";
    public const string LargeTechnology = "logistica-1";
    public const string AdvancedTechnology = "logistica-2";

    /// <summary>Tiers beyond the Base warehouse.</summary>
    public static ImmutableArray<string> HigherIds { get; } = [LargeId, AdvancedId];

    /// <summary>What the two technologies unlock, for the technology-tree validation.</summary>
    public static ImmutableDictionary<string, string> TechnologyEffects { get; } =
        ImmutableDictionary<string, string>.Empty
            .Add(LargeTechnology, BaseId).Add(AdvancedTechnology, BaseId);

    public static bool IsWarehouse(string id) => id is BaseId or LargeId or AdvancedId;

    public static ImmutableArray<string> RequiredTechnologies(string id) => id switch
    {
        LargeId => [LargeTechnology],
        AdvancedId => [LargeTechnology, AdvancedTechnology],
        _ => []
    };

    public static bool IsUnlocked(string id, IEnumerable<string> unlocked) =>
        RequiredTechnologies(id).All(unlocked.Contains);

    public static bool AreIn(GameCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return HigherIds.All(catalog.BuildingsById.ContainsKey);
    }

    /// <summary>The two higher definitions: 3x and 10x the storage, at the tier multipliers.</summary>
    public static IEnumerable<BuildingDefinition> Define(BuildingDefinition source,
        decimal largeMultiplier, decimal advancedMultiplier)
    {
        ArgumentNullException.ThrowIfNull(source);
        yield return Tier(LargeId, " grande", 3, largeMultiplier);
        yield return Tier(AdvancedId, " avanzato", 10, advancedMultiplier);

        BuildingDefinition Tier(string id, string suffix, int storage, decimal price) => source with
        {
            Id = id,
            Name = source.Name + suffix,
            Cost = ResourceBundle.FromAmounts(source.Cost.Amounts.Select(p =>
                KeyValuePair.Create(p.Key, ResourceAmount.FromUnits(p.Value.Units * price)))),
            StoragePerBuilding = source.StoragePerBuilding!.Scale(storage)
        };
    }

    /// <summary>Copies that count for the next price: the whole family for warehouses.</summary>
    public static int Acquired(IEnumerable<V15PurchaseCounter> counters, string id)
    {
        ArgumentNullException.ThrowIfNull(counters);
        return IsWarehouse(id)
            ? checked(counters.Where(c => IsWarehouse(c.FamilyId)).Sum(c => c.Acquired))
            : counters.Single(c => c.FamilyId == id).Acquired;
    }

    /// <summary>A checkpoint written before RC109 has no row for these tiers: that means
    /// none owned. Partially present rows are left alone, so validation rejects them.</summary>
    public static V15CityCampaignSnapshot WithMissingRows(V15CityCampaignSnapshot city, GameCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(city);
        if (!AreIn(catalog) || city.OtherBuildings.Any(b => HigherIds.Contains(b.BuildingId)) ||
            city.PurchaseCounters.Any(c => HigherIds.Contains(c.FamilyId)))
            return city;
        return city with
        {
            OtherBuildings = [.. city.OtherBuildings, .. HigherIds.Select(id => new BuildingState(id, 0, 0))],
            PurchaseCounters = [.. city.PurchaseCounters, .. HigherIds.Select(id => new V15PurchaseCounter(id, 0))]
        };
    }
}
