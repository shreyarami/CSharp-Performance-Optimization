using System;
using System.Collections.Generic;

namespace PerformanceOptimization;

internal static class DataGenerator
{
    public static List<SalesRecord> CreateRecords(int count, int categoryCount)
    {
        var records = new List<SalesRecord>(count);
        for (int i = 0; i < count; i++)
        {
            string category = $"CAT-{i % categoryCount:D4}";
            records.Add(new SalesRecord(i, category, (i % 500) / 10m));
        }
        return records;
    }

    public static string[] CreateQueries(int count, int categoryCount)
    {
        var queries = new string[count];
        for (int i = 0; i < count; i++)
            queries[i] = $"CAT-{(i * 37) % categoryCount:D4}";
        return queries;
    }
}
