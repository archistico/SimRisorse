using SimRisorse.Core.Sessions;

namespace SimRisorse.Core.Food;

/// <summary>
/// RC106: price parameters that are not part of the building catalog (copy growth,
/// tier multipliers and the school). A session uses <see cref="Current"/> unless a
/// caller explicitly supplies another policy; the desktop and every save loader never do.
/// Entry costs come from the GameScenario and the food catalog given to the session.
/// </summary>
public sealed record V15ConstructionPricing
{
    public V15ConstructionPricing(V14TierConstructionRules tiers, V14SchoolConstructionRules school)
    {
        Tiers = tiers ?? throw new ArgumentNullException(nameof(tiers));
        School = school ?? throw new ArgumentNullException(nameof(school));
    }

    public V14TierConstructionRules Tiers { get; }
    public V14SchoolConstructionRules School { get; }

    /// <summary>The live rules of every playable v15 campaign.</summary>
    public static V15ConstructionPricing Current { get; } = new(
        V14TierConstructionRules.Candidate,
        new V14SchoolConstructionRules(V14SchoolConstructionRules.Candidate.Cost,
            V14SchoolConstructionRules.Candidate.GrowthFactor, ["small-house"]));
}
