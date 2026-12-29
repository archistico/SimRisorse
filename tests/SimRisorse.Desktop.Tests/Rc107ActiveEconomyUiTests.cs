using SimRisorse.Application.Benchmarks;
using SimRisorse.Core.Construction;
using SimRisorse.Desktop.Presentation;
using SimRisorse.Infrastructure.Persistence;
using Xunit;

namespace SimRisorse.Desktop.Tests;

/// <summary>RC107: the v15 window quotes and explains exactly the active rules.</summary>
public sealed class Rc107ActiveEconomyUiTests
{
    private static string NewPath() => Path.Combine(Path.GetTempPath(),
        "SimRisorse.RC107." + Guid.NewGuid().ToString("N"), "v15.sqlite3");

    [Fact]
    public void NewColonyShowsCurveAPricesAndTheMintResearch()
    {
        var vm = V15PreviewViewModel.CreateForPreview(NewPath());
        vm.Initialize();
        var mint = vm.Buildings.Single(row => row.SourceId == "mint" && row.Tier == ProductionTier.Base);
        Assert.False(mint.Unlocked);
        Assert.Contains("Industria I", mint.Requirements);
        Assert.Contains(mint.CostLines, line => line.Text.Contains("3.360", StringComparison.Ordinal));
        Assert.Contains(mint.CostLines, line => line.Text.Contains("2.560", StringComparison.Ordinal));
        vm.SelectedTechnology = vm.Technologies.Single(row => row.Id == "industria-1");
        Assert.Contains(vm.SelectedTechnologyUnlocks, row => row.Label == "Zecca · Base");
    }

    [Fact]
    public void V14KeepsItsOwnPricesAndUnlocks()
    {
        var vm = V14PreviewViewModel.CreateForPreview(NewPath());
        vm.Initialize();
        var mint = vm.Buildings.Single(row => row.FamilyId == "mint" && row.Tier == ProductionTier.Base);
        Assert.Contains(mint.CostLines, line => line.Text.Contains("210", StringComparison.Ordinal));
        Assert.DoesNotContain("Industria I", mint.Requirements);
    }

    [Fact]
    public void ExistingSaveKeepsItsMintAndAppliesNewRulesOnlyToPurchases()
    {
        var path = NewPath();
        try
        {
            // A campaign saved before RC107: one mint, no research at all.
            var fx = V15BenchmarkFixture.Create();
            string[] owned = ["coal-mine", "gold-mine", "gold-smelter", "mint"];
            var city = fx.Start.CityCampaign;
            var old = fx.Start with
            {
                CityCampaign = city with
                {
                    ProductiveFamilies = [.. city.ProductiveFamilies.Select(f => owned.Contains(f.FamilyId)
                        ? f with { Base = new TierOccupancy(1, 0) } : f)],
                    PurchaseCounters = [.. city.PurchaseCounters.Select(c => owned.Contains(c.FamilyId)
                        ? c with { Acquired = 1 } : c)]
                }
            };
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            new V15SqliteFoodSaveStore(path, fx.Baseline, fx.School, fx.Technologies, fx.Depot).Save(old);

            var vm = V15PreviewViewModel.CreateForPreview(path);
            vm.Initialize();
            Assert.True(vm.Load());
            var mint = vm.Buildings.Single(row => row.SourceId == "mint" && row.Tier == ProductionTier.Base);
            Assert.Equal(1, mint.Count);
            Assert.False(mint.Unlocked);
            vm.SelectedBuilding = mint;
            Assert.True(vm.CanAssignSelectedOne);
            Assert.Equal("120", vm.Resources.Single(row => row.Id == "planks").Quantity);
            // 220 x 8 x 1.08 can never fit in the initial store: say how to fix it.
            var smelter = vm.Buildings.Single(row => row.SourceId == "gold-smelter" && row.Tier == ProductionTier.Base);
            Assert.True(smelter.Unlocked);
            Assert.Contains("costruisci altri Magazzini", smelter.Diagnosis);
        }
        finally
        {
            var folder = Path.GetDirectoryName(path)!;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
