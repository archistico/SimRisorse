using SimRisorse.Application.Benchmarks;
using SimRisorse.Application.Scenarios;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Economy;
using Xunit;

namespace SimRisorse.Application.Tests;

/// <summary>RC108-RC109: Large and Advanced mints in natural campaigns.</summary>
public sealed class Rc108HigherMintTests
{
    [Theory]
    [InlineData(E4bStorageOption.Atomic)]
    [InlineData(E4bStorageOption.Installments)]
    [InlineData(E4bStorageOption.WarehouseTiers)]
    public void LargeMintIsFullyPaidAfterItsResearch(E4bStorageOption option)
    {
        var run = E4bHigherMintBenchmark.Run(ProductionTier.Large, option, ProductionTier.Large, 8).Campaign;
        Assert.Equal("pass", run.Outcome);
        var payments = run.Events.Where(e => e.Action is "build-mint@Large" or "instalment-mint").ToArray();
        // 3360 x 2.6 and 2560 x 2.6: the same price whatever the payment form.
        Assert.Equal(ResourceBundle.Create(("planks", 8736m), ("stone", 6656m)),
            payments.Aggregate(ResourceBundle.Empty, (sum, e) => sum + e.Paid));
        Assert.True(payments[0].ElapsedSeconds >= run.IndustryResearchSeconds);
        Assert.NotNull(run.FirstCoinsSeconds);
    }

    [Fact]
    public void AdvancedMintPaidAtOnceNeedsFarMoreWarehouses()
    {
        var atomic = E4bHigherMintBenchmark.Run(ProductionTier.Advanced,
            E4bStorageOption.Atomic, ProductionTier.Large, 16);
        var higher = E4bHigherMintBenchmark.Run(ProductionTier.Advanced,
            E4bStorageOption.WarehouseTiers, ProductionTier.Large, 16, 4);
        Assert.Equal("pass", atomic.Campaign.Outcome);
        Assert.Equal("pass", higher.Campaign.Outcome);
        Assert.True(atomic.Campaign.Warehouses >= 40);
        Assert.True(higher.Campaign.Warehouses <= 8);
        Assert.True(atomic.WarehousePlanks > 5 * higher.WarehousePlanks);
    }


    [Theory]
    [InlineData(ProductionTier.Base)]
    [InlineData(ProductionTier.Large)]
    [InlineData(ProductionTier.Advanced)]
    public void EveryChainSuppliesTenModules(ProductionTier chain)
    {
        var steps = E4bHigherMintBenchmark.BuildSteps(ProductionTier.Advanced, chain, 4);
        foreach (var family in new[] { "coal-mine", "gold-mine", "gold-smelter" })
            Assert.Equal(10, steps.Where(s => s.StartsWith($"build-{family}@", StringComparison.Ordinal))
                .Sum(s => s.Split('@')[1] switch { "Large" => 3, "Advanced" => 10, _ => 1 }));
    }

    [Fact]
    public void InvalidCasesAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => E4bHigherMintBenchmark.Run(
            ProductionTier.Base, E4bStorageOption.Atomic, ProductionTier.Base, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => E4bHigherMintBenchmark.Run(
            ProductionTier.Large, E4bStorageOption.Atomic, ProductionTier.Advanced, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => E4bHigherMintBenchmark.Run(
            ProductionTier.Large, (E4bStorageOption)99, ProductionTier.Large, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => E4bHigherMintBenchmark.Run(
            ProductionTier.Large, E4bStorageOption.Atomic, ProductionTier.Large, -1));
    }
}
