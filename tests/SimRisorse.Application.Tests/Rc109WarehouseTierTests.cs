using SimRisorse.Application.Benchmarks;
using SimRisorse.Application.Scenarios;
using SimRisorse.Core.Economy;
using SimRisorse.Core.Food;
using SimRisorse.Core.Research;
using SimRisorse.Core.Sessions;
using Xunit;

namespace SimRisorse.Application.Tests;

/// <summary>RC109: Large and Advanced warehouses of the playable v15.</summary>
public sealed class Rc109WarehouseTierTests
{
    private static readonly V15EconomyRules Active = V15EconomyRules.Active();

    private static V15FoodIndustryCampaignSession Session(string[] technologies, int warehouses = 0)
    {
        var fx = V15BenchmarkFixture.Create().With(Active);
        var city = fx.Start.CityCampaign;
        var start = fx.Start with
        {
            CityCampaign = city with
            {
                UnlockedTechnologyIds = [.. technologies],
                OtherBuildings = [.. city.OtherBuildings.Select(b => b.BuildingId == "warehouse" ? b with { Count = warehouses } : b)],
                PurchaseCounters = [.. city.PurchaseCounters.Select(c => c.FamilyId == "warehouse" ? c with { Acquired = warehouses } : c)],
                Resources = ResourceBundle.FromAmounts(city.Resources.Amounts.Where(p => p.Key is not ("planks" or "stone"))) +
                    ResourceBundle.Create(("planks", 1000m), ("stone", 1000m))
            }
        };
        return new(start, Active.Baseline, fx.School, fx.Technologies, fx.Depot, Active.Food, Active.Construction);
    }

    [Theory]
    [InlineData("warehouse-large", new string[0], false)]
    [InlineData("warehouse-large", new[] { "logistica-1" }, true)]
    [InlineData("warehouse-advanced", new[] { "logistica-1" }, false)]
    [InlineData("warehouse-advanced", new[] { "logistica-1", "logistica-2" }, true)]
    public void EachTierNeedsItsLogisticsResearch(string id, string[] technologies, bool allowed)
    {
        var session = Session(technologies);
        var before = session.Snapshot();
        var result = session.BuildCityBuilding(id, 1);
        Assert.Equal(allowed ? V14CivicConstructionFailure.None : V14CivicConstructionFailure.MissingResearch, result.Failure);
        if (!allowed) Assert.Same(before, session.Snapshot());
    }

    [Theory]
    [InlineData("warehouse-large", 260, 156, 1500)]
    [InlineData("warehouse-advanced", 650, 390, 5000)]
    public void TiersCostAndStoreWhatTheRulesDeclare(string id, int planks, int stone, int storage)
    {
        var session = Session(["logistica-1", "logistica-2"]);
        var before = V15CityStorage.Calculate(Active.Baseline, session.Snapshot().CityCampaign);
        var built = session.BuildCityBuilding(id, 1);
        Assert.Equal(ResourceBundle.Create(("planks", planks), ("stone", stone)), built.Cost);
        var after = V15CityStorage.Calculate(Active.Baseline, session.Snapshot().CityCampaign);
        foreach (var resource in new[] { "planks", "coins", "pencils" })
            Assert.Equal(before[resource].Units + storage, after[resource].Units);
    }

    [Fact]
    public void AllTiersShareOneProgressivePrice()
    {
        var session = Session(["logistica-1", "logistica-2"], warehouses: 2);
        // 260 x 1.08^2 and 156 x 1.08^2, rounded up; then the Base price has three copies behind it.
        Assert.Equal(ResourceBundle.Create(("planks", 304m), ("stone", 182m)),
            session.BuildCityBuilding("warehouse-large", 1).Cost);
        Assert.Equal(ResourceBundle.Create(("planks", 126m), ("stone", 76m)),
            session.BuildCityBuilding("warehouse", 1).Cost);
    }

    [Fact]
    public void ACheckpointWithAnUnresearchedTierIsRejected()
    {
        var fx = V15BenchmarkFixture.Create().With(Active);
        var forged = fx.Start.CityCampaign with
        {
            OtherBuildings = [.. fx.Start.CityCampaign.OtherBuildings.Select(b =>
                b.BuildingId == "warehouse-large" ? b with { Count = 1 } : b)],
            PurchaseCounters = [.. fx.Start.CityCampaign.PurchaseCounters.Select(c =>
                c.FamilyId == "warehouse-large" ? c with { Acquired = 1 } : c)]
        };
        Assert.Throws<ArgumentException>(() => V15CityCampaignValidator.ValidateNative(
            Active.Baseline, forged, fx.School, fx.Technologies));
    }

    [Fact]
    public void HistoricalRulesAndSharedTreeStayUnchanged()
    {
        Assert.False(V15WarehouseTiers.AreIn(V15EconomyRules.Historical().Baseline.Catalog));
        foreach (var id in new[] { "logistica-1", "logistica-2" })
        {
            Assert.True(TechnologyCatalog.ProposedTierTree.TryGet(id, out var shared));
            Assert.False(shared!.Available);
            Assert.True(Active.Technologies.TryGet(id, out var live));
            Assert.True(live!.Available);
            Assert.Equal(shared.Cost, live.Cost);
        }
    }
}
