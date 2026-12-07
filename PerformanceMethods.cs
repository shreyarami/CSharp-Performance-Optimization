using System.Collections.Generic;

namespace PerformanceOptimization;

internal static class PerformanceMethods
{
    // Baseline: repeatedly scan every record. This performs O(records × queries) work.
    public static long CountByCategoryBaseline(
        List<SalesRecord> records,
        IEnumerable<string> categories)
    {
        long total = 0;

        foreach (string category in categories)
        {
            int count = 0;
            foreach (SalesRecord record in records)
            {
                if (record.Category == category)
                    count++;
            }

            total += count;
        }

        return total;
    }

    // Optimized: build a reusable index in one pass, then answer each query
    // with an average O(1) dictionary lookup.
    public static long CountByCategoryOptimized(
        List<SalesRecord> records,
        IEnumerable<string> categories)
    {
        var countsByCategory = new Dictionary<string, int>();

        foreach (SalesRecord record in records)
        {
            countsByCategory.TryGetValue(record.Category, out int current);
            countsByCategory[record.Category] = current + 1;
        }

        long total = 0;
        foreach (string category in categories)
        {
            if (countsByCategory.TryGetValue(category, out int count))
                total += count;
        }

        return total;
    }
}
