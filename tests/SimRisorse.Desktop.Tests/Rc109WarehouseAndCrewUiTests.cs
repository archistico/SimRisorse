using Microsoft.Data.Sqlite;
using SimRisorse.Application.Benchmarks;
using SimRisorse.Core.Construction;
using SimRisorse.Core.Food;
using SimRisorse.Desktop.Presentation;
using SimRisorse.Infrastructure.Persistence;
using Xunit;

namespace SimRisorse.Desktop.Tests;

/// <summary>RC109: higher warehouses and ten-worker mints in the v15 window.</summary>
public sealed class Rc109WarehouseAndCrewUiTests
{
    private static void WithSlot(Action<string> test)
    {
        var folder = Path.Combine(Path.GetTempPath(), "SimRisorse.RC109." + Guid.NewGuid().ToString("N"));
        try { test(Path.Combine(folder, "v15.sqlite3")); }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    private static V15PreviewViewModel Open(string path)
    {
        var vm = V15PreviewViewModel.CreateForPreview(path);
        vm.Initialize();
        return vm;
    }

    private static V15BuildingRow Mint(V15PreviewViewModel vm) =>
        vm.Buildings.Single(row => row.SourceId == "mint" && row.Tier == ProductionTier.Base);

    [Fact]
    public void LockedWarehousesAreListedWithPriceCapacityAndResearch() => WithSlot(path =>
    {
        var vm = Open(path);
        foreach (var (id, name, cost, storage, research) in new[]
        {
            ("warehouse-large", "Magazzino grande", "260", "1.500", "Logistica I"),
            ("warehouse-advanced", "Magazzino avanzato", "650", "5.000", "Logistica II")
        })
        {
            var row = vm.Buildings.Single(b => b.Id == id);
            Assert.Equal(name, row.Name);
            Assert.False(row.Unlocked);
            Assert.True(PixelGlyph.Supports(row.GlyphKey));
            Assert.Equal(V15BuildingSector.Logistics, V15BuildingSectors.For(row));
            Assert.Contains(research, row.Requirements);
            Assert.Contains(row.CostLines, line => line.Text.StartsWith(cost + " ", StringComparison.Ordinal));
            Assert.Contains(row.CapacityLines, line => line.Text.StartsWith(storage + " ", StringComparison.Ordinal));
        }
    });

    [Fact]
    public void LogisticsTechnologiesShowTheWarehousesTheyUnlock() => WithSlot(path =>
    {
        var vm = Open(path);
        vm.SelectedTechnology = vm.Technologies.Single(t => t.Id == "logistica-1");
        Assert.Equal("Magazzino · Grande", Assert.Single(vm.SelectedTechnologyUnlocks).Label);
        vm.SelectedTechnology = vm.Technologies.Single(t => t.Id == "logistica-2");
        Assert.Equal("Magazzino · Avanzato", Assert.Single(vm.SelectedTechnologyUnlocks).Label);
    });

    [Fact]
    public void NewColoniesUseTenWorkerMintsAndKeepThemAfterReload() => WithSlot(path =>
    {
        var vm = Open(path);
        Assert.Equal(10, Mint(vm).CrewSize);
        Assert.Contains("squadre complete da 10", Mint(vm).Description);
        Assert.True(vm.Save());
        Assert.Equal(10, Mint(Open(path)).CrewSize);
    });

    [Fact]
    public void ASaveWrittenBeforeRc109LoadsWithItsOldCrewAndNoHigherWarehouses() => WithSlot(path =>
    {
        // The historical rules write exactly the rows the game wrote before RC109.
        var fx = V15BenchmarkFixture.Create();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        new V15SqliteFoodSaveStore(path, fx.Baseline, fx.School, fx.Technologies, fx.Depot).Save(fx.Start);
        using (var connection = new SqliteConnection($"Data Source={path};Pooling=False"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM building_stock WHERE building_id LIKE 'warehouse-%'";
            Assert.Equal(0L, command.ExecuteScalar());
        }
        var vm = Open(path);
        Assert.Equal(1, Mint(vm).CrewSize);
        Assert.Equal(0, vm.Buildings.Single(b => b.Id == "warehouse-large").Count);
        Assert.True(vm.Save());
        var again = Open(path);
        Assert.Equal(1, Mint(again).CrewSize);
        Assert.Equal(0, again.Buildings.Single(b => b.Id == "warehouse-advanced").Count);
    });
}
