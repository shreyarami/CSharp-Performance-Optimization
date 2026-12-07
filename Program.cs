using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace PerformanceOptimization;

internal static class Program
{
    private const int RecordCount = 200_000;
    private const int QueryCount = 5_000;
    private const int CategoryCount = 1_000;

    private static void Main()
    {
        Console.WriteLine("C# Performance Optimization Demonstration");
        Console.WriteLine($"Records: {RecordCount:N0} | Queries: {QueryCount:N0}");
        Console.WriteLine();

        List<SalesRecord> records = DataGenerator.CreateRecords(RecordCount, CategoryCount);
        string[] queries = DataGenerator.CreateQueries(QueryCount, CategoryCount);

        // Warm-up helps reduce first-run/JIT effects in the measurements.
        _ = PerformanceMethods.CountByCategoryBaseline(records, queries.Take(20));
        _ = PerformanceMethods.CountByCategoryOptimized(records, queries.Take(20));

        Measurement baseline = Measure(
            "Baseline: scan the full list for every query",
            () => PerformanceMethods.CountByCategoryBaseline(records, queries));

        Measurement optimized = Measure(
            "Optimized: build an index once, then use dictionary lookups",
            () => PerformanceMethods.CountByCategoryOptimized(records, queries));

        Console.WriteLine();
        Console.WriteLine("Correctness check:");
        Console.WriteLine($"Baseline total:  {baseline.Result:N0}");
        Console.WriteLine($"Optimized total: {optimized.Result:N0}");
        Console.WriteLine($"Results match:   {baseline.Result == optimized.Result}");

        if (baseline.Result != optimized.Result)
            Environment.ExitCode = 1;

        Console.WriteLine();
        Console.WriteLine("Save the figures above in reports/Profiling-Results.md.");
        Console.WriteLine("For deeper profiling, run this project with Visual Studio Diagnostic Tools.");
    }

    private static Measurement Measure(string name, Func<long> action)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long allocatedBefore = GC.GetTotalAllocatedBytes(true);
        var stopwatch = Stopwatch.StartNew();
        long result = action();
        stopwatch.Stop();
        long allocatedBytes = GC.GetTotalAllocatedBytes(true) - allocatedBefore;

        Console.WriteLine(name);
        Console.WriteLine($"  Elapsed time: {stopwatch.Elapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"  Allocated:    {allocatedBytes / 1024.0 / 1024.0:N2} MB");

        return new Measurement(result, stopwatch.Elapsed.TotalMilliseconds, allocatedBytes);
    }

    private sealed record Measurement(long Result, double Milliseconds, long AllocatedBytes);
}
