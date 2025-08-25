# Feature Todo: Make CLI More Coherent

## Feature Description
Move the CLI out of the testing folder into a more appropriate utils folder to improve project organization.

## Current Structure Analysis
- CLI is currently in `Packman.Testing.Cli/` 
- Contains: Program.cs, TestRunner.cs, DetailLevel.cs, TestStatistics.cs
- Uses System.CommandLine package
- References Packman.Testing project

## Todo List
- [x] Explore current CLI structure in tests
- [x] Create utils folder structure (rename `Packman.Testing.Cli` to `Packman.Util.Cli`)
- [x] Update namespace references from `Packman.Testing.Cli` to `Packman.Util.Cli`
- [x] Update project references and dependencies
- [x] Update solution file references
- [x] Test the moved CLI functionality

## Implementation Notes
- Follow existing pattern seen in `Packman.Util.ORLibraryTxtConverter`
- Maintain all existing functionality
- Update namespaces consistently

## Completion Summary
✅ **All tasks completed successfully!**

**Changes Made:**
- Moved CLI from `Packman.Testing.Cli/` to `Packman.Util.Cli/`
- Updated all namespace references to `Packman.Util.Cli`
- Added missing project reference to `Packman` project
- Updated solution file to place project in Utils folder instead of Testing folder
- Verified functionality with test data: CLI works correctly

**Files Modified:**
- `Packman.sln` - Updated project references and folder structure
- `Packman.Util.Cli/TestRunner.cs` - Added using statements for `Packman` and `Packman.Testing`
- `Packman.Util.Cli/Packman.Util.Cli.csproj` - Added `Packman` project reference

**Testing Results:**
- Build succeeds without errors
- CLI help output displays correctly
- Test execution works with sample data (e.g., test case "1 2502505 1")
- Performance comparison functionality intact