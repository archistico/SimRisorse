using SimRisorse.Application.Benchmarks;
using SimRisorse.Application.Scenarios;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using SimRisorse.Core.Sessions;
using Xunit;

namespace SimRisorse.Application.Tests;

/// <summary>RC106-RC107: Curve A paid by a natural campaign with the playable rules.</summary>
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
    public void SessionsWithoutExplicitRulesKeepTheHistoricalPrices()
    {
        var fx = V15BenchmarkFixture.Create();
        var implicitRules = new V15FoodIndustryCampaignSession(fx.Start, fx.Baseline,
            fx.School, fx.Technologies, fx.Depot);
        var first = implicitRules.BuildCityProducer("stonecutter", ProductionTier.Base, 1);
        Assert.True(first.Succeeded);
        // One stonecutter is already owned: 30 x 1.15 and 10 x 1.15, rounded up.
        Assert.Equal(ResourceBundle.Create(("planks", 35m), ("stone", 12m)), first.Cost);
        Assert.Equal(1.15m, V15ConstructionRules.Historical.Tiers.GrowthFactor);
        Assert.Equal(ResourceBundle.Create(("planks", 120m), ("stone", 80m)),
            V15ConstructionRules.Historical.School.Cost);
    }

    [Fact]
    public void ExplicitCurveAIsChargedByTheRealSession()
    {
        var fx = V15BenchmarkFixture.Create().With(V15EconomyRules.Active());
        var prices = V15EconomyRules.Active();
        var session = new V15FoodIndustryCampaignSession(fx.Start, prices.Baseline,
            fx.School, fx.Technologies, fx.Depot, prices.Food, prices.Construction);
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
        var prices = V15EconomyRules.Active();
        Assert.Equal(ResourceBundle.Create(("planks", 3360m), ("stone", 2560m)),
            prices.Baseline.Catalog.BuildingsById["mint"].Cost);
        Assert.Equal(ResourceBundle.Create(("planks", 240m), ("stone", 160m)), prices.Construction.School.Cost);
        Assert.Equal(1.08m, prices.Food.CostGrowthFactor);
        foreach (var original in fx.Baseline.Catalog.Buildings)
        {
            var priced = prices.Baseline.Catalog.BuildingsById[original.Id];
            Assert.Equal(original.Prerequisites.AsEnumerable(), priced.Prerequisites.AsEnumerable());
            Assert.Equal(original, priced with { Cost = original.Cost, Prerequisites = original.Prerequisites });
        }
        Assert.Equal(fx.Baseline.InitialResources, prices.Baseline.InitialResources);
        Assert.Equal(fx.Baseline.InitialBuildings.AsEnumerable(), prices.Baseline.InitialBuildings
            .Where(b => !V15WarehouseTiers.HigherIds.Contains(b.BuildingId)));
    }

    [Theory]
    [InlineData(E4bPaymentRegime.HistoricalAtomic)]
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
        var run = E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAAtomic, 0, maxSeconds: 120);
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
            E4bCurveANaturalBenchmark.Run(E4bPaymentRegime.CurveAAtomic, 0, maxSeconds: -1));
    }

    [Fact]
    public void ActivePricesMatchTheApprovedCurveStudy()
    {
        var active = V15EconomyRules.Active();
        var study = new E4bEconomicCurveStudy();
        var curve = E4bEconomicCurveStudy.Curves.Single(c => c.Id == "A");
        foreach (var building in active.Baseline.Catalog.Buildings
            .Where(b => !b.IsScenarioFixed && b.Id != V15LegacyProducerAdapter.RetiredFamilyId &&
                !V15WarehouseTiers.HigherIds.Contains(b.Id)))
            Assert.Equal(study.EntryCost(curve, building.Id), building.Cost);
        foreach (var site in active.Food.Sites)
            Assert.Equal(study.EntryCost(curve, site.Id), site.BaseCost);
        Assert.Equal(study.EntryCost(curve, "school"), active.Construction.School.Cost);
        Assert.Equal(curve.CopyGrowth, active.Construction.Tiers.GrowthFactor);
        Assert.Equal(curve.LargeMultiplier, active.Construction.Tiers.LargeMultiplier);
        Assert.Equal(curve.AdvancedMultiplier, active.Construction.Tiers.AdvancedMultiplier);
    }

    [Fact]
    public void OnlyTheBaseMintRequiresResearchAndItIsIndustriaOne()
    {
        var active = V15EconomyRules.Active();
        var gated = active.Construction.Families(active.Baseline.Catalog)
            .Where(f => f.Get(ProductionTier.Base).RequiredTechnologies.Length > 0).ToArray();
        Assert.Equal("mint", Assert.Single(gated).FamilyId);
        Assert.Equal(["industria-1"], gated[0].Get(ProductionTier.Base).RequiredTechnologies.ToArray());
    }

    [Theory]
    [InlineData(false, V14TierActionFailure.MissingResearch)]
    [InlineData(true, V14TierActionFailure.InsufficientResources)]
    public void MintPurchaseIsGatedByResearchBeforeMaterials(bool researched, V14TierActionFailure expected)
    {
        var fx = V15BenchmarkFixture.Create().With(V15EconomyRules.Active());
        var active = V15EconomyRules.Active();
        var city = fx.Start.CityCampaign;
        var start = fx.Start with
        {
            CityCampaign = city with
            {
                ProductiveFamilies = [.. city.ProductiveFamilies.Select(f => f.FamilyId == "gold-smelter"
                    ? f with { Base = new TierOccupancy(1, 0) } : f)],
                PurchaseCounters = [.. city.PurchaseCounters.Select(c => c.FamilyId == "gold-smelter"
                    ? c with { Acquired = 1 } : c)],
                UnlockedTechnologyIds = researched ? ["estrazione-1", "industria-1"] : []
            }
        };
        var session = new V15FoodIndustryCampaignSession(start, active.Baseline, fx.School,
            fx.Technologies, fx.Depot, active.Food, active.Construction);
        Assert.Equal(expected, session.BuildCityProducer("mint", ProductionTier.Base, 1).Failure);
        Assert.Equal(start.CityCampaign.Resources, session.Snapshot().CityCampaign.Resources);
    }

    [Theory]
    [InlineData(E4bPaymentRegime.CurveAAtomic)]
    [InlineData(E4bPaymentRegime.CurveAInstallments)]
    public void NaturalMintNeverPrecedesItsResearch(E4bPaymentRegime regime)
    {
        var run = E4bCurveANaturalBenchmark.Run(regime, 8);
        Assert.Equal("pass", run.Outcome);
        Assert.NotNull(run.IndustryResearchSeconds);
        Assert.True(run.Events.First(e => e.Action is "build-mint" or "instalment-mint").ElapsedSeconds
            >= run.IndustryResearchSeconds);
    }
}
