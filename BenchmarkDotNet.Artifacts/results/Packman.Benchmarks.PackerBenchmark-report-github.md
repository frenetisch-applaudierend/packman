```

BenchmarkDotNet v0.14.0, Debian GNU/Linux 12 (bookworm) (container)
11th Gen Intel Core i7-11370H 3.30GHz, 1 CPU, 8 logical and 4 physical cores
.NET SDK 9.0.302
  [Host]     : .NET 9.0.7 (9.0.725.31616), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  DefaultJob : .NET 9.0.7 (9.0.725.31616), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI


```
| Method      | Mean     | Error     | StdDev    | Gen0      | Gen1     | Allocated |
|------------ |---------:|----------:|----------:|----------:|---------:|----------:|
| PackOptimal | 5.788 ms | 0.0726 ms | 0.0644 ms | 3804.6875 | 140.6250 |  22.69 MB |
