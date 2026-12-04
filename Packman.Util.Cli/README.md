# Packman CLI Utilities

Command-line utilities for testing, analyzing, and working with 3D bin packing data using the Packman library.

## Installation

Build the CLI tool from source:

```bash
dotnet build Packman.Util.Cli
```

## Usage

```bash
dotnet run --project Packman.Util.Cli -- [command] [options]
```

Or build and run the compiled version:

```bash
dotnet build Packman.Util.Cli -o ./build
./build/Packman.Util.Cli [command] [options]
```

## Commands

### `reference` - Reference Test Data

Work with reference test data files for algorithm validation and performance comparison.

```bash
# Run all test cases from a reference file
dotnet run --project Packman.Util.Cli -- reference testdata.json

# Run specific test cases with moderate detail
dotnet run --project Packman.Util.Cli -- reference testdata.json --test-case "Test 1" --test-case "Test 5" --detail moderate

# Run with full details and algorithm comparison
dotnet run --project Packman.Util.Cli -- reference testdata.json --detail full --compare-all

# Run with timeout per test case
dotnet run --project Packman.Util.Cli -- reference testdata.json --timeout 30 --detail summary

# Pack with a different packing goal
dotnet run --project Packman.Util.Cli -- reference testdata.json --goal quality
```

**Parameters:**
- `<inputfile>` (required): Path to input file containing reference test data in JSON format
- `-t, --test-case <name>`: Specific test case(s) to run (can be specified multiple times, default: run all)
- `-d, --detail <level>`: Detail level for output - `Summary`, `Moderate`, or `Full` (default: `Summary`)
- `--compare-all`: Compare all available algorithms and orientations (default: `False`)
- `--timeout <seconds>`: Timeout in seconds for Packman's packing of each test case, 0 = no timeout (default: 0). A case that times out is reported as `TIMEOUT`, skips the legacy packer (which cannot be interrupted) and is left out of the summary statistics.
- `-g, --goal <goal>`: Packing goal - `Speed`, `Balanced`, `Quality`, or `Compatibility` (default: `Balanced`); see `PackingGoal`

**Detail Levels:**
- **Summary**: Basic results showing packed item counts and timing
- **Moderate**: Additional information about packing efficiency and comparisons
- **Full**: Complete details including individual item placement information

### `orlibrary` - OR-Library Format Conversion

Convert OR-Library benchmark text files to JSON format for use with other Packman tools.

```bash
# Convert OR-Library file to JSON (output to stdout)
dotnet run --project Packman.Util.Cli -- orlibrary benchmark.txt

# Convert and save to file
dotnet run --project Packman.Util.Cli -- orlibrary benchmark.txt > converted.json

# Process multiple files
for file in *.txt; do
    dotnet run --project Packman.Util.Cli -- orlibrary "$file" > "${file%.txt}.json"
done
```

**Parameters:**
- `<input-file>` (required): Path to OR-Library text file to convert

**Input Format:**
The OR-Library format consists of:
- Test case identifier line
- Expected results line (6 numbers: case_id, total_items, packed_items, volume_util%, packed_vol%, runtime)
- Container dimensions line (3 numbers: width, height, depth)
- Number of item types line (1 number)
- Item lines (8 numbers each: id, width, width_flag, height, height_flag, depth, depth_flag, quantity)
  - Each `_flag` is 1 if the item may stand on that dimension and 0 if not. The converter ignores the flags.

**Output Format:**
JSON format compatible with other Packman utilities, containing:
- Test case identification and metadata
- Container specifications
- Item definitions with dimensions and quantities
- Expected results for validation

## Examples

### Convert and Run an OR-Library Benchmark

```bash
# 1. Convert an OR-Library benchmark
dotnet run --project Packman.Util.Cli -- orlibrary benchmark_case1.txt > benchmark1.json

# 2. Run reference tests on it with detailed output
dotnet run --project Packman.Util.Cli -- reference benchmark1.json \
    --detail full \
    --compare-all \
    --timeout 60
```

## Error Handling

The CLI provides meaningful error messages for common issues:

- **File not found**: Clear message indicating missing input files
- **Invalid format**: Detailed information about format expectations
- **Timeout handling**: Graceful handling of long-running operations

### Exit Codes

| Code | Meaning |
|------|---------|
| 0 | Success. For `reference`, every requested test case ran or timed out; Packman packing fewer items than the legacy packer is a result, not an error. |
| 1 | `reference`: the input file or a requested `--test-case` is missing (checked before any case runs). `orlibrary`: the input file is missing or an entry is malformed; the JSON written so far holds the entries before it. |
| 130 / 143 | Cancelled by Ctrl+C or SIGTERM. |

## Performance Notes

- **Parallel processing**: Reference tests can utilize multiple CPU cores
- **Cancellation**: Long-running operations support cancellation (Ctrl+C)

## Integration

These CLI tools are designed to work together and integrate with:

- **Data pipelines**: JSON input/output for easy integration with other tools
- **CI/CD systems**: Exit codes and structured output for automated testing
- **Benchmarking**: Standardized formats for performance comparison