# Feature Todo: CLI Subcommand for Large Order Datasets

## Feature Description
Add a new `orders` subcommand to `Packman.Util.Cli` for working with a large source file of orders (each order contains one or more items to be packed; no container is included in the source file). Containers will be provided externally by benchmarks or tests. The subcommand enables:
- Computing descriptive statistics over many orders (for analysis and data hygiene)
- Generating smaller, representative samples suitable for tests and benchmarks

The tool must handle very large inputs efficiently (streaming; low memory), emit results to stdout (JSON-first), and provide deterministic sampling via a random seed.

## Scope
- Input: a file containing many orders (items-only; no container in source data).
- Operations:
  - `stats`: summarize dataset characteristics
  - `sample`: extract a subset (random or stratified) into an output file/stdout
- Output formats:
  - JSON (default). Optionally table/CSV for quick inspection (nice-to-have)

## Non-Goals
- Solving/packing inside this command (keep focus on dataset utilities)
- Modifying source data in-place

## Data Model & Input Format
- Decide and document the supported formats:
  - Preferred: JSON Lines (one JSON object per line) for streaming
  - Also consider: a single JSON array (streamed with Utf8JsonReader)
- Define a minimal schema representing an order (items-only):
  - items: list of { width/height/depth, quantity, optional id/sku }
  - optional order metadata: { id, tags, notes }
- Note: Container dimensions are not part of the source. Benchmarks/tests will provide containers separately.
- Back-compat: consider adapters to/from existing `TestItem` types; `TestCaseInput` (which includes container) can be produced later when a container is supplied by the caller.

## CLI Design (proposed)
- Root: `packman-util orders <command> [options]`
- Commands:
  - `stats`:
    - `--input <path>` (required)
    - `--format <jsonl|json>` (default: auto-detect)
    - Outputs JSON summary to stdout
  - `sample`:
    - `--input <path>` (required)
    - `--output <path|->` (default: `-` for stdout)
    - `--count <n>` or `--fraction <0..1>` (mutually exclusive)
    - `--seed <int>` (default: fixed value for determinism)
    - `--stratify-by <items|item-volume>` (optional)
    - `--format <jsonl|json>` (default: auto-detect)

## Statistics (initial set)
- Counts: orders, total items, distinct items (by dimension/id)
- Distributions:
  - items-per-order (min/avg/p50/p95/max)
  - item dimensions (min/avg/max per axis)
  - total item volume per order (sum of item volumes)
- Data quality:
  - invalid/malformed lines, zero/negative quantities, oversized items (count)

## Sampling (initial set)
- Random sampling without replacement (deterministic via `--seed`)
- Optionally stratified by:
  - items-per-order buckets
  - total item volume buckets
- Preserve original order id/metadata if present

## Performance & Robustness
- Streaming read with `StreamReader` (JSONL) or `Utf8JsonReader` (array)
- Avoid loading full file into memory
- Culture-invariant numeric parsing; defensive input validation
- Clear error messages to stderr; non-zero exit codes on failure

## Deliverables
- New `OrdersCommand` with `stats` and `sample` subcommands
- Parser(s) and model adapters for supported input formats
- Unit tests: parsing, stats correctness, sampling determinism
- Integration tests: end-to-end on small fixtures
- README updates: top-level and `Packman.Util.Cli` usage
- Optional: `.vscode/tasks.json` entries for sample invocations

## Acceptance Criteria
- Can compute stats on a large JSONL input using O(1) memory and complete within reasonable time
- Can generate a reproducible sample with `--seed` and exact `--count`
- Emits valid JSON to stdout; errors to stderr with non-zero exit code
- Includes tests covering happy path and common error cases
- Documented usage with copy-pastable examples

## Open Questions
- Source schema: introduce an items-only order schema and provide a mapper to `TestCaseInput` when a container is supplied by the caller?
- Should we support gzip-compressed inputs transparently?
- Do we need CSV export for stats?

## Task Breakdown

### 1) Foundations
- [ ] Define and document the input schema(s) and detection rules
- [ ] Create `OrdersCommand` and sub-commands (`stats`, `sample`)
- [ ] Add plumbing to `Program.cs` to register the new command

### 2) Parsing & Models
- [ ] Implement JSONL reader (streaming, tolerant to whitespace)
- [ ] Implement JSON array reader (streaming via `Utf8JsonReader`)
- [ ] Map parsed records to internal model (items, quantities, optional metadata)
- [ ] Validate inputs (dimensions > 0, quantities >= 0, sizes within int range)

### 3) Stats
- [ ] Implement rolling counters/aggregates (min/max/sum/mean)
- [ ] Implement distribution buckets (items-per-order, total item volume)
- [ ] Emit JSON summary (schema documented)
- [ ] Unit tests for stats on a small fixture

### 4) Sampling
- [ ] Implement deterministic RNG with `--seed`
- [ ] Implement simple random sampling without replacement
- [ ] Implement optional stratified sampling by chosen attribute
- [ ] Output sample in same format as input (JSONL/JSON)
- [ ] Unit tests for determinism and size correctness

### 5) Integration & DX
- [ ] Add sample dataset fixtures under `Packman.Testing/Data/Orders/`
- [ ] Add integration tests running the CLI end-to-end
- [ ] Update `Readme.md` and add CLI usage docs under `Packman.Util.Cli/`
- [ ] Add `.vscode/tasks.json` entries for common runs

### 6) Performance & CI
- [ ] Benchmark on a large synthetic file; note memory/time
- [ ] Add GitHub Actions job to build and run tests

### 7) Polish
- [ ] Helpful error messages and exit codes
- [ ] `--version` and `--verbose` support at root/command level (optional)
- [ ] Code comments and XML docs for public surfaces

## Nice-to-Have Extensions (future)
- Support gzip inputs via file extension detection
- Additional `orders validate` command for deep schema checks/dedup
- CSV/tabular stats output for quick spreadsheet analysis