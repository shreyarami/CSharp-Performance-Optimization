# C# Performance Optimization Project

## Objective
Compare a repeated full-list scan with an indexed lookup for repeated category-count queries.

## Requirements
- .NET 8 SDK
- Visual Studio 2022 (optional, for Diagnostic Tools)

## Run
```bash
dotnet run --project src/PerformanceOptimization/PerformanceOptimization.csproj -c Release
```

The application creates a deterministic synthetic dataset, warms up both methods, measures elapsed time and allocated bytes, and checks that both methods return the same result.

## Profiling in Visual Studio
1. Open the `.csproj` in Visual Studio.
2. Select the **Release** configuration.
3. Choose **Debug > Performance Profiler**.
4. Select **CPU Usage** and, if available, **.NET Object Allocation Tracking**.
5. Start profiling and run the application.
6. Save/export the profiler report into `reports/` and record the observed results in `reports/Profiling-Results.md`.

## Notes
The project does not contain fabricated Visual Studio profiler screenshots or machine-independent performance claims. Timing and allocation values vary by computer, runtime, and workload. Run the benchmark on your system and paste the measured values into the report.
