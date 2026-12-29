using System.Collections.Immutable;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Content;
using SimRisorse.Core.Sessions;

namespace SimRisorse.Core.Food;

/// <summary>
/// Construction rules that are not part of the building catalog: copy growth, tier
/// multipliers, the school and the families whose Base tier needs research. Entry
/// costs come from the GameScenario and the food catalog given to the same session.
/// </summary>
public sealed record V15ConstructionRules
{
    public V15ConstructionRules(V14TierConstructionRules tiers, V14SchoolConstructionRules school,
        IEnumerable<string>? researchedBaseFamilies = null)
    {
        Tiers = tiers ?? throw new ArgumentNullException(nameof(tiers));
        School = school ?? throw new ArgumentNullException(nameof(school));
        ResearchedBaseFamilies = (researchedBaseFamilies ?? []).ToImmutableHashSet(StringComparer.Ordinal);
    }

    public V14TierConstructionRules Tiers { get; }
    public V14SchoolConstructionRules School { get; }
    /// <summary>Families whose Base tier already requires their first technology.</summary>
    public ImmutableHashSet<string> ResearchedBaseFamilies { get; }

    public ImmutableArray<TieredProductionFamily> Families(GameCatalog catalog) =>
        TieredProductionCatalog.FromCatalog(catalog, Tiers.LargeMultiplier, Tiers.AdvancedMultiplier,
            ResearchedBaseFamilies);

    /// <summary>Rules before RC107. A session without explicit rules keeps them, so the
    /// published benchmarks remain reproducible; the game passes its own rules.</summary>
    public static V15ConstructionRules Historical { get; } = new(
        V14TierConstructionRules.Candidate,
        new V14SchoolConstructionRules(V14SchoolConstructionRules.Candidate.Cost,
            V14SchoolConstructionRules.Candidate.GrowthFactor, ["small-house"]));
}
