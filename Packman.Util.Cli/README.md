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

### `orders` - Order Dataset Analysis

Work with large order datasets containing items-only data. Useful for statistical analysis and sampling of real-world packing scenarios.

#### `orders stats` - Compute Dataset Statistics

Analyze order datasets to understand item distribution patterns, volumes, and other statistical properties.

```bash
# Analyze orders from a JSON file and output statistics to stdout
dotnet run --project Packman.Util.Cli -- orders stats --input orders.json

# Analyze orders from a zipped JSON file and save statistics to file
dotnet run --project Packman.Util.Cli -- orders stats --input orders.json.zip --output stats.json

# Basic usage with required parameters
dotnet run --project Packman.Util.Cli -- orders stats --input path/to/orders.json.zip --output stats.json
```

**Parameters:**
- `--input <path>` (required): Path to orders input file (JSON or zipped JSON format)
- `--output <path>`: Output path for statistics, or `-` for stdout (default: `-`)

**Output Format:**
The statistics output includes:
- Total number of orders processed
- Distribution by total items per order
- Distribution by distinct items per order  
- Distribution by total item volume buckets
- Volume bucket size used for analysis

#### `orders sample` - Extract Representative Subset

Create representative samples from large order datasets using various sampling strategies.

```bash
# Extract exactly 100 orders with deterministic sampling
dotnet run --project Packman.Util.Cli -- orders sample --input orders.json.zip --count 100 --seed 1337 --output sample.json

# Extract 10% of orders using fractional sampling
dotnet run --project Packman.Util.Cli -- orders sample --input orders.json --fraction 0.1 --output sample.json

# Stratified sampling by item count with custom seed
dotnet run --project Packman.Util.Cli -- orders sample --input orders.json.zip --count 50 --stratify-by items --seed 42 --output stratified_sample.json

# Stratified sampling by item volume
dotnet run --project Packman.Util.Cli -- orders sample --input orders.json.zip --count 200 --stratify-by item-volume --output volume_sample.json

# Guided sampling using existing statistics
dotnet run --project Packman.Util.Cli -- orders sample --input orders.json.zip --count 100 --stats existing_stats.json --output guided_sample.json
```

**Parameters:**
- `--input <path>` (required): Path to orders input file (JSON or zipped JSON format)
- `--output <path>`: Output path for sampled orders, or `-` for stdout (default: `-`)
- `--count <number>`: Exact number of orders to sample (mutually exclusive with `--fraction`)
- `--fraction <decimal>`: Fraction (0..1] of orders to sample (mutually exclusive with `--count`)
- `--seed <number>`: Random seed for deterministic sampling (default: 1337)
- `--stratify-by <strategy>`: Stratification method - `items` or `item-volume` (optional)
- `--stats <path>`: Path to statistics JSON file to guide sampling distribution (optional)

**Sampling Strategies:**
- **Simple random**: No stratification, pure random selection
- **Stratified by items**: Maintains distribution of total items per order
- **Stratified by item-volume**: Maintains distribution of total item volume per order
- **Statistics-guided**: Uses existing statistics file to maintain similar distributions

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
- `--timeout <seconds>`: Timeout in seconds for each test case, 0 = no timeout (default: 0)
- `-g, --goal <goal>`: Packing goal - `Speed`, `Balanced`, or `Quality` (default: `Balanced`); see `PackingGoal`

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
- Item lines (8 numbers each: id, width, height, length, depth, weight, quantity, value)

**Output Format:**
JSON format compatible with other Packman utilities, containing:
- Test case identification and metadata
- Container specifications
- Item definitions with dimensions and quantities
- Expected results for validation

## Examples

### Complete Workflow Example

Here's a complete example of analyzing and working with order data:

```bash
# 1. First, analyze your order dataset
dotnet run --project Packman.Util.Cli -- orders stats \
    --input large_orders.json.zip \
    --output dataset_stats.json

# 2. Create a stratified sample for testing
dotnet run --project Packman.Util.Cli -- orders sample \
    --input large_orders.json.zip \
    --count 1000 \
    --stratify-by item-volume \
    --stats dataset_stats.json \
    --seed 12345 \
    --output test_sample.json

# 3. Convert OR-Library benchmark for comparison
dotnet run --project Packman.Util.Cli -- orlibrary benchmark_case1.txt > benchmark1.json

# 4. Run reference tests with detailed output
dotnet run --project Packman.Util.Cli -- reference benchmark1.json \
    --detail full \
    --compare-all \
    --timeout 60
```



## Data Formats

### Order Data Format (JSON)

```json
[
  {
    "id": 12345,
    "items": [
      {
        "id": 1001,
        "quantity": 5,
        "dimensions": {
          "widthMm": 100,
          "heightMm": 50,
          "depthMm": 80,
          "weightG": 500,
          "volumeMm3": 400000
        }
      }
    ]
  }
]
```

### Statistics Output Format (JSON)

```json
{
  "ordersCount": 10000,
  "volumeBucketSizeMm3": 1000000,
  "byTotalItems": {
    "1": 1500,
    "2": 2300,
    "5": 1200
  },
  "byDistinctItems": {
    "1": 2000,
    "2": 1800,
    "3": 1200
  },
  "byTotalItemVolumeBucketMm3": {
    "0": 500,
    "1000000": 3000,
    "5000000": 2500
  }
}
```

## Error Handling

The CLI provides meaningful error messages for common issues:

- **File not found**: Clear message indicating missing input files
- **Invalid format**: Detailed information about format expectations
- **Parameter conflicts**: Helpful guidance when mutually exclusive options are used
- **Timeout handling**: Graceful handling of long-running operations

## Performance Notes

- **Large datasets**: The tools are optimized for processing large order datasets efficiently
- **Memory usage**: Streaming processing is used where possible to handle large files
- **Parallel processing**: Reference tests can utilize multiple CPU cores
- **Cancellation**: Long-running operations support cancellation (Ctrl+C)

## Integration

These CLI tools are designed to work together and integrate with:

- **Data pipelines**: JSON input/output for easy integration with other tools
- **CI/CD systems**: Exit codes and structured output for automated testing
- **Analysis workflows**: Statistics and sampling for data science workflows
- **Benchmarking**: Standardized formats for performance comparison