using System.Globalization;
using System.Text.Json;
using SimRisorse.Application.Benchmarks;

namespace SimRisorse.Simulation;

/// <summary>RC106: natural campaigns paying Curve A (the playable v15 rules), atomically or with mint
/// instalments, next to the historical prices. Never opens or writes a player save.</summary>
internal static class E4bCurveANaturalCommand
{
    public static int Run(string[] args)
    {
        try
        {
            string? output = null;
            int? maxSeconds = null;
            for (var i = 1; i < args.Length; i += 2)
            {
                if (i + 1 >= args.Length) throw new ArgumentException("Missing argument for: " + args[i]);
                if (args[i] == "--output" && output is null && args[i + 1].Length > 0) output = args[i + 1];
                else if (args[i] == "--max-seconds" && maxSeconds is null &&
                    int.TryParse(args[i + 1], NumberStyles.None, CultureInfo.InvariantCulture, out var limit))
                    maxSeconds = limit;
                else throw new ArgumentException("Invalid or duplicate option: " + args[i]);
            }
            var paths = output is null ? null : new[]
            {
                Path.Combine(Path.GetFullPath(output), "e4b-curve-a-natural.json"),
                Path.Combine(Path.GetFullPath(output), "e4b-curve-a-natural.csv")
            };
            if (paths is not null && paths.Any(File.Exists))
                throw new IOException("Curve A natural outputs already exist; choose a new directory.");
            var runs = E4bCurveANaturalBenchmark.RunAll(maxSeconds);
            var csv = E4bCurveANaturalBenchmark.ToCsv(runs);
            if (paths is not null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(paths[0])!);
                File.WriteAllText(paths[0], JsonSerializer.Serialize(new
                {
                    E4bCurveANaturalBenchmark.Version,
                    ApprovalStatus = "curve-A-and-mint-research-active-in-v15/instalments-not-playable",
                    Runs = runs
                }, new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(paths[1], csv);
            }
            Console.Write(csv);
            return 0;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or
            OverflowException or IOException or UnauthorizedAccessException or AggregateException)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
