using BenchmarkDotNet.Running;
using Packman.Benchmarks;

BenchmarkRunner.Run<PackerBenchmark>(args: args);
