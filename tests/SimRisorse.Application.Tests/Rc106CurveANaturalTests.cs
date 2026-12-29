using SimRisorse.Application.Benchmarks;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using Xunit;

namespace SimRisorse.Application.Tests;

/// <summary>RC106/P2: Curve A paid by a natural campaign, never by the playable game.</summary>
public sealed class Rc106CurveANaturalTests
{
    private static ResourceBundle Paid(E4bCurveANaturalRun run, string action) => run.Events
        .Where(e => e.Action == action).Aggregate(ResourceBundle.Empty, (sum, e) => sum + e.Paid);

    private static ResourceBundle BothMints()
    {
        var study = new E4bEconomicCurveStudy();
        var curve = E4bEconomicCurveStudy.Curves.Single(c => c.Id == "A");
        return study.Quote(curve, "mint", ProductionTier.Base, 0, 2);
    }

    [Fact]
    public void SessionsWithoutExplicitPricingKeepTheLivePrices()
    {
        var fx = V15BenchmarkFixture.Create();
        var implicitRules = new V15FoodIndustryCampaignSession(fx.Start, fx.Baseline,
            fx.School, fx.Technologies, fx.Depot);
        var first = implicitRules.BuildCityProducer("stonecutter", ProductionTier.Base, 1);
        Assert.True(first.Succeeded);
        // One stonecutter is already owned: 30 x 1.15 and 10 x 1.15, rounded up.
        Assert.Equal(ResourceBundle.Create(("planks", 35m), ("stone", 12m)), first.Cost);
        Assert.Equal(1.15m, V15ConstructionPricing.Current.Tiers.GrowthFactor);
        Assert.Equal(ResourceBundle.Create(("planks", 120m), ("stone", 80m)),
            V15ConstructionPricing.Current.School.Cost);
    }

    [Fact]
    public void ExplicitCurveAIsChargedByTheRealSession()
    {
        var fx = V15BenchmarkFixture.Create();
        var prices = E4bCurveANaturalBenchmark.CurveAPrices(fx);
        var session = new V15FoodIndustryCampaignSession(fx.Start, prices.Baseline,
            fx.School, fx.Technologies, fx.Depot, prices.Food, prices.Pricing);
        var before = session.Snapshot().CityCampaign.Resources;
        var built = session.BuildCityProducer("stonecutter", ProductionTier.Base, 1);
        Assert.True(built.Succeeded);
        Assert.Equal(ResourceBundle.Create(("planks", 33m), ("stone", 11m)), built.Cost);
        Assert.Equal(before - built.Cost, session.Snapshot().CityCampaign.Resources);
    }

    [Fact]
    public void CurveAChangesOnlyPrices()
    {
        var fx = V15BenchmarkFixture.Create();
        var prices = E4bCurveANaturalBenchmark.CurveAPrices(fx);
        Assert.Equal(ResourceBundle.Create(("planks", 3360m), ("stone", 2560m)),
            prices.Baseline.Catalog.BuildingsById["mint"].Cost);
        Assert.Equal(ResourceBundle.Create(("planks", 240m), ("stone", 160m)), prices.Pricing.School.Cost);
        Assert.Equal(1.08m, prices.Food.CostGrowthFactor);
        foreach (var original in fx.Baseline.Catalog.Buildings)
            Assert.Equal(original, prices.Baseline.Catalog.BuildingsById[original.Id] with { Cost = original.Cost });
        Assert.Equal(fx.Baseline.InitialResources, prices.Baseline.InitialResources);
        Assert.Equal(fx.Baseline.InitialBuildings.AsEnumerable(), prices.Baseline.InitialBuildings.AsEnumerable());
    }

    [Theory]
    [InlineData(E4bPaymentRegime.CurrentAtomic)]
    [InlineData(E4bPaymentRegime.CurveAAtomic)]
    [InlineData(E4bPaymentRegime.CurveAInstallments)]
    public void NaturalCampaignReachesTwoRunningMints(E4bPaymentRegime regime)
    {
        var run = E4bCurveANaturalBenchmark.Run(regime, 2);
        Assert.Equal("pass", run.Outcome);
        Assert.False(run.Diagnostic);
        Assert.True(run.FirstMintBuiltSeconds < run.FirstCoinsSeconds);
        Assert.True(run.FirstCoinsSeconds <= run.SecondMintBuiltSeconds);
        Assert.True(run.SecondMintBuiltSeconds < run.TwoMintsRunningSeconds);
        Assert.Equal(run.Events.Sum(e => e.Paid["planks"].Units), run.PlanksPaid);
        Assert.Equal(run.Events.Sum(e => e.Paid["stone"].Units), run.StonePaid);
    }

    [Fact]
    public void InstallmentsPayTheSameMintsAndSaveOnlyWarehouses()
    {
        var atomic = E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAAtomic, 2);
        var rates = E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAInstallments, 2);
        Assert.Equal(BothMints(), Paid(atomic, "build-mint"));
        Assert.Equal(BothMints(), Paid(rates, "instalment-mint"));
        Assert.Equal(ResourceBundle.Empty, Paid(rates, "build-mint"));
        Assert.Equal(0, atomic.InstallmentsPaid);
        Assert.True(rates.Warehouses < atomic.Warehouses);
        // Every other purchase is identical: no material is lost or granted by the escrow.
        Assert.Equal(atomic.PlanksPaid - Paid(atomic, "support-warehouse")["planks"].Units,
            rates.PlanksPaid - Paid(rates, "support-warehouse")["planks"].Units);
        Assert.Equal(atomic.StonePaid - Paid(atomic, "support-warehouse")["stone"].Units,
            rates.StonePaid - Paid(rates, "support-warehouse")["stone"].Units);
    }

    [Fact]
    public void RunsAreReproducible()
    {
        var first = E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAInstallments, 4);
        var second = E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAInstallments, 4);
        Assert.Equal(E4bCurveANaturalBenchmark.ToCsv([first]), E4bCurveANaturalBenchmark.ToCsv([second]));
        Assert.Equal(first.Events, second.Events);
    }

    [Fact]
    public void ShortHorizonIsDiagnosticAndNeverAMilestone()
    {
        var run = E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAAtomic, 0, 120);
        Assert.True(run.Diagnostic);
        Assert.Equal("timeout", run.Outcome);
        Assert.Null(run.FirstMintBuiltSeconds);
        Assert.Null(run.TwoMintsRunningSeconds);
    }

    [Fact]
    public void InvalidRequestsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            E4bCurveANaturalBenchmark.Run((E4bPaymentRegime)99, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAAtomic, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAAtomic, 0, -1));
    }
}
