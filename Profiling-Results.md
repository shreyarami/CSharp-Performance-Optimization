# Profiling Results — Fill in After Running

## Environment
- Date:
- Computer / CPU:
- RAM:
- Operating system:
- .NET SDK/runtime:
- Build configuration: Release
- Dataset: 200,000 records; 1,000 categories; 5,000 queries

## Benchmark output
Run:
`dotnet run --project src/PerformanceOptimization/PerformanceOptimization.csproj -c Release`

| Method | Elapsed time (ms) | Allocated memory (MB) | Total result |
|---|---:|---:|---:|
| Baseline full scan | Enter measured value | Enter measured value | Enter measured value |
| Optimized dictionary index | Enter measured value | Enter measured value | Enter measured value |

- Results match (True/False):
- Attach/export Visual Studio CPU Usage and allocation report here:

## Interpretation
The baseline scans all records for every query. Its work grows approximately with records × queries. The optimized method builds a category-count dictionary in one pass and then uses dictionary lookups. This changes the main work to approximately records + queries, at the cost of memory for the index.

Do not submit estimated figures as measured results. Use the output from your own computer and attach the profiler export if your evaluator requires it.
