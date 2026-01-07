# BugSweeper Video Template - Copilot Instructions

## Repository Overview

**BugSweeper** is an automated testing framework for Electronic Gaming Machines (EGMs), providing NUnit-based testing infrastructure for video gaming content. The repository contains a C# .NET 8.0 test project (~3,000 lines of code, ~1.1MB size) that facilitates automated test creation and execution on EGM hardware. This is a template repository designed to be forked for specific game testing projects.

**Primary Purpose**: Automated testing of gaming content including game rules, base game outcomes, bonus games, and PGO (Program Graphic Object) screenshot capture for regulatory compliance.

**Key Technologies**:
- .NET 8.0 SDK (requires version 8.x or later, tested with dotnet 10.0.100)
- C# with implicit usings and nullable reference types enabled
- NUnit 4.4.0-beta.1 testing framework with NUnitLite console runner
- BugSweeper 0.1.0-pre.94 framework (from internal NuGet source)
- Runtime: Windows x64 (self-contained, single-file publish enabled)

## Build & Validation Instructions

### Environment Requirements

**CRITICAL**: This project requires access to internal NuGet package sources at `gears.insideigt.com:9099`. Building will fail outside the corporate network or on self-hosted runners without this access. The GitHub workflow uses `self-hosted` runners with the `upm-deploy` label for this reason.

### Build Commands (In Order)

**Always run these commands from the repository root:**

1. **Restore NuGet packages** (REQUIRED first step, ~50 seconds):
   ```bash
   dotnet restore
   ```
   - Must complete successfully before building
   - Accesses internal NuGet sources: Tools, GGAMF, and NuGet.org
   - Failure indicates network/authentication issues with internal sources
   - Error NU1301 means the internal NuGet server is unreachable

2. **Build the project** (~10-30 seconds):
   ```bash
   dotnet build Tests --no-restore
   ```
   - The `--no-restore` flag is CRITICAL - always include it after running restore
   - Builds the Tests project only (not the solution)
   - Solution file is `BugSweeper.sln`, project is `Tests/Tests.csproj`

3. **Run tests via dotnet** (variable time, depends on EGM connection):
   ```bash
   dotnet run --project Tests -- [NUnitLite arguments]
   ```
   - Tests require a running EGM with UTP connection (default: localhost:5780)
   - Use `--where "cat==YourCategory"` to run specific test categories
   - Use `--workers=4` for parallel execution
   - Tests will fail if no EGM is available - this is expected in CI environments

4. **Publish for deployment** (~15-45 seconds):
   ```bash
   dotnet publish -c Release
   ```
   - Output: `Tests/bin/Release/net8.0/win-x64/publish/Tests.exe`
   - Creates self-contained, single-file executable for Windows x64

### CI Workflow Details

**GitHub Actions Workflows**:
- **build-test.yml**: Runs on PRs when `.cs` or `.csproj` files are changed
  - Triggers: `opened`, `synchronize`, `reopened`, `ready_for_review` on PRs to main
  - Runs on: `self-hosted` runners with `upm-deploy` label (required for internal NuGet access)
  - Steps: Ensure dotnet 8.x installed → Checkout → `dotnet restore` → `dotnet build Tests --no-restore`
  - **NOTE**: Tests are NOT run in CI - only build validation
  
- **bypass-build-test.yml**: Runs when no code files changed
  - Ensures "Build & test" status check passes for documentation-only PRs
  - Runs on: `ubuntu-latest`

**Build Validation Only**: The CI workflow validates that code compiles but does NOT run tests (tests require EGM hardware connection).

### Common Issues & Workarounds

**Issue**: `NU1301: Resource temporarily unavailable (gears.insideigt.com:9099)`
- **Cause**: Internal NuGet server not accessible (network, VPN, authentication)
- **Workaround**: Must be on corporate network or use self-hosted runner with access
- **Not fixable**: This is by design - external environments cannot build

**Issue**: Tests fail with connection errors
- **Cause**: No EGM available at configured address/port (appsettings.json)
- **Expected**: Tests require physical/virtual EGM hardware - normal in dev environments
- **Workaround**: Configure `appsettings.json` ConnectionSettings or skip test execution

## Project Architecture & Layout

### Directory Structure

```
/
├── .github/
│   └── workflows/          # CI workflows (build-test.yml, bypass-build-test.yml)
├── Tests/                  # Main test project directory
│   ├── Builders/           # Builder pattern implementations
│   │   └── PGO/           # PGO test orchestrator builders
│   ├── Configuration/      # Configuration file models
│   │   └── PGO/           # PGO-specific config (PGOSettings.cs, pgo_egm_configuration.yml)
│   ├── Constants/          # Constant values and enumerations
│   │   ├── GGA/           # GGA platform constants (ButtonNames, StatusDatabasePaths)
│   │   └── LanguageCodes.cs
│   ├── Controllers/        # High-level business logic orchestration
│   │   ├── Egm/           # Direct EGM control (EgmLanguageController)
│   │   └── *.cs           # UTP-based controllers (GameCycle, Denom, Snippet, etc.)
│   ├── Extensions/         # Extension methods for framework classes
│   │   └── Egm/           # EGM-specific extensions (AscentEgmExtensions)
│   ├── Facades/            # Abstraction layer for UTP modules
│   │   └── *.cs           # Module facades (Buttons, StatusDatabase, SAE, Screenshot, etc.)
│   ├── Interfaces/         # Contract definitions (IModuleFacade, IProvider, IUtpCommandService)
│   ├── Models/             # Data transfer objects (SnippetData)
│   ├── Orchestrators/      # Complex multi-step test workflows
│   │   ├── PGO/           # PGO screenshot orchestration
│   │   └── GameplayOrchestrator.cs
│   ├── Providers/          # Data providers and state accessors
│   │   └── *.cs           # StatusDatabase query providers (GameStatus, Language, etc.)
│   ├── Services/           # Business logic and external integrations
│   │   └── PGO/           # PGO screenshot services
│   ├── Utilities/          # Helper classes and extensions
│   │   ├── PGO/           # PGO image processing
│   │   ├── UtpCommonStudio/ # UTP command extensions (AutomationCommandExtensions)
│   │   ├── EgmConfigurationUtilities.cs
│   │   └── SnippetXmlParser.cs
│   ├── Validators/         # Validation logic (ReelsValidator)
│   ├── appsettings.json    # Runtime configuration (connection, PGO settings)
│   ├── egm_configuration.yml # EGM test configuration (themes, games, denominations)
│   ├── ExampleTests.cs     # Example test implementations
│   ├── PGOCaptureTest.cs   # PGO screenshot capture test
│   ├── Program.cs          # NUnitLite console runner entry point
│   ├── Tests.csproj        # Project file
│   ├── GlobalUsings.cs     # Global using directives
│   └── GlobalSuppressions.cs
├── docs/                   # Documentation
│   ├── PGOCaptureTest.md   # PGO capture test guide
│   └── StatusDatabasePaths.md # Guide for updating status paths
├── Images/                 # Repository images
├── BugSweeper.sln          # Solution file
├── nuget.config            # NuGet package sources (CRITICAL: internal sources required)
├── .editorconfig           # Code style settings
├── .gitignore             # Git ignore patterns
└── README.md              # Comprehensive project documentation

**File Count**: 64 C# files across the Tests directory.
```

### Key Configuration Files

**Tests/Tests.csproj**:
- TargetFramework: net8.0
- OutputType: Exe (console application)
- RuntimeIdentifier: win-x64 (Windows x64 only)
- PublishSingleFile: true (single executable output)
- Key packages: BugSweeper, NUnit, NUnitLite, Microsoft.NET.Test.Sdk

**nuget.config** (repository root):
- Internal sources: `http://gears.insideigt.com:9099/nuget/tools/`, `http://gears.insideigt.com:9099/nuget/ggamf/v3/index.json`
- Public source: NuGet.org
- **CRITICAL**: Build fails without access to internal sources

**appsettings.json** (Tests/):
- ConnectionSettings: EGM address and UTP port (default: localhost:5780)
- PGOSettings: Screenshot directories, snippet directory, game type, enabled languages, delays
- Copied to output directory as `PreserveNewest`

**egm_configuration.yml** (Tests/):
- Defines test themes, games, and denomination configurations
- YAML format with Themes → Games → Denominations hierarchy
- See docs/PGOCaptureTest.md and README.md for detailed format

**.editorconfig**:
- Enforces coding standards: file-scoped namespaces, var usage, UTF-8 strings
- CRLF line endings, 4-space indents for C#, 2-space for YAML/JSON
- Private field naming: camelCase with underscore prefix

### Architectural Patterns (Detailed)

**Base Classes** (inherit from BugSweeper framework):
- `EgmTestBase`: All test classes inherit from this. Provides `Egm` (direct EGM control API), `Utp` (UTP client), and `CancellationToken`.
- `ModuleFacadeBase`: All facades inherit from this. Requires `IUtpCommandService`, exposes `ModuleName` property.
- `StatusDatabaseProviderBase`: Providers querying StatusDatabase inherit from this. Provides typed value retrieval methods.

**Pattern Usage**:
1. **Facades** (`Facades/`): Wrap UTP modules. Implement `IModuleFacade`. Examples: `ButtonsFacade`, `StatusDatabaseFacade`, `SaeFacade`, `GameRulesFacade`, `ScreenshotFacade`, `GameSpeedFacade`, `GGAInfoFacade`.

2. **Controllers** (`Controllers/`): Coordinate facades/services for domain features. Examples: `GameCycleController`, `DenomController`, `SnippetController`, `LanguageMenuController` (UTP-based), `GambleController`, `GameSpeedController`, `ReSpinController`, `GameFeatureController`. Direct EGM operations in `Controllers/Egm/` (e.g., `EgmConfigurationController` for full EGM configuration orchestration, `EgmLanguageController` for EGM language management).

3. **Providers** (`Providers/`): Read-only data access. Implement `IProvider`. Many inherit from `StatusDatabaseProviderBase`. Examples: `GameStatusProvider`, `LanguageProvider`, `PaytableProvider`, `GameRulesProvider`, `BankProvider`, `GambleProvider`, `WinProvider`, `GameInfoProvider`, `ConfigurationProvider`.

4. **Services** (`Services/`): Stateless business logic. Core: `UtpCommandService` (in BugSweeper package). PGO services in `Services/PGO/`: `BaseGameScreenshotService`, `BonusGameScreenshotService`, `GameRulesScreenshotService`, `PGOScreenshotService`, `PGODirectoryService`, `PGOScreenshotFileNameService`, `BannerAttachmentService`.

5. **Orchestrators** (`Orchestrators/`): Multi-step workflows. Examples: `PGOTestOrchestrator` (in `Orchestrators/PGO/`), `GameplayOrchestrator`.

6. **Builders** (`Builders/`): Fluent object construction. Example: `PGOTestOrchestratorBuilder` (in `Builders/PGO/`).

7. **Validators** (`Validators/`): Reusable validation logic. Example: `ReelsValidator`.

### Important Constants & Utilities

**Constants/GGA/StatusDatabasePaths.cs** (723 lines, ~40KB):
- Contains hundreds of constant paths for querying game status via StatusDatabase
- Pattern: `public const string PropertyName = $"{Base}.PropertyPath";`
- **Maintenance**: See docs/StatusDatabasePaths.md for updating process (query UTP, use AI to sync)

**Constants/GGA/ButtonNames.cs**:
- Standard button name constants for UTP button commands

**Constants/LanguageCodes.cs**:
- Language code definitions (e.g., "en-US", "es-ES") and `AllLanguageCodes` array

**Utilities/UtpCommonStudio/AutomationCommandExtensions.cs**:
- Extension methods for parsing UTP responses: `GetBooleanResult()`, `GetJsonNodeResult()`, `GetImageArrayResult()`

**Utilities/SnippetXmlParser.cs**:
- Parses snippet XML files for reel positions and game state data

**Utilities/EgmConfigurationUtilities.cs**:
- Helper methods for working with `egm_configuration.yml`

**Utilities/PGO/PGOImageProcessor.cs**:
- Image processing utilities for PGO screenshots

**Extensions/Egm/AscentEgmExtensions.cs**:
- Extension methods for `AscentEgm` class
- `AddCreditsAndBypassStartingChooser()`: Adds credits and handles automatic chooser menu bypass

### Test Files

**ExampleTests.cs**:
- Demonstrates framework usage: adding credits, playing games, UTP module queries, cashout/handpay handling
- Reference implementation for writing new tests

**PGOCaptureTest.cs**:
- Automated PGO screenshot capture for regulatory submission
- Captures base game, bonus game, and game rules screenshots across all languages/denominations
- See docs/PGOCaptureTest.md for comprehensive usage guide
- Requires XML snippet files in configured directory

## Coding Standards & Conventions

**C# Features**:
- Primary constructors (C# 12): Preferred for simple dependency injection
- File-scoped namespaces: Always use (enforced by .editorconfig)
- Implicit usings: Enabled globally (see GlobalUsings.cs)
- Nullable reference types: Enabled

**Naming**:
- Public members: PascalCase
- Private fields: camelCase (prefix with underscore if instance field)
- Async methods: Suffix with `Async`

**Documentation**:
- All public APIs require XML documentation (`<summary>`, `<param>`, `<returns>`, `<exception>`)

**Error Handling**:
- Use meaningful exception types and messages
- Document exceptions in XML comments

**Async Patterns**:
- All I/O operations use async/await
- Methods accept `CancellationToken` parameter (typically `ct = default`)

## Test Writing Guidelines

**Test Structure**:
- Inherit from `EgmTestBase`
- Use `[TestFixture]` attribute on class
- Use `[Test]` attribute on test methods
- Follow Arrange-Act-Assert pattern

**Example**:
```csharp
[TestFixture]
public class MyTests : EgmTestBase
{
    [Test]
    public async Task MyTest()
    {
        // Arrange
        var facade = new ButtonsFacade(/* dependencies */);
        
        // Act
        await facade.PressButton("Spin", CancellationToken);
        
        // Assert
        Assert.That(Egm.GetState(), Is.EqualTo(GameState.Playing));
    }
}
```

## Adding New Components

**Adding a Facade**:
1. Create in `Facades/`, inherit from `ModuleFacadeBase`, implement `IModuleFacade`
2. Override `ModuleName` property with UTP module name
3. Constructor accepts `IUtpCommandService` via primary constructor
4. Use `SendCommandAsync` or `SendCommandGetResponseAsync` for UTP commands
5. Add XML documentation

**Adding a Controller**:
1. Create in `Controllers/` (or `Controllers/Egm/` for direct EGM operations)
2. Inject dependencies via primary constructor
3. Implement business logic using facades/services
4. Add XML documentation

**Adding a Provider**:
1. Create in `Providers/`, implement `IProvider`
2. For StatusDatabase queries: inherit from `StatusDatabaseProviderBase`
3. Use primary constructor for dependencies
4. Use `GetStatusValueAsync<T>()` for typed retrieval
5. Add XML documentation

**Adding a Service**:
1. Create in `Services/` (or `Services/PGO/` for PGO-specific)
2. Keep stateless when possible
3. Define interface in `Interfaces/` if needed
4. Use primary constructor
5. Add XML documentation

## Critical Information for Agents

**Trust These Instructions**: The build process is well-defined. Do NOT attempt workarounds for NuGet errors - they indicate environment issues, not code problems.

**Do NOT**:
- Try to fix NU1301 errors by modifying nuget.config (they're environment-specific)
- Run tests in CI (they require EGM hardware)
- Change runtime identifier from win-x64 (games run on Windows only)
- Remove `--no-restore` from build commands (it's required for correct incremental builds)

**DO**:
- Always run `dotnet restore` before `dotnet build`
- Use `dotnet build Tests` (not the solution) to match CI workflow
- Check appsettings.json for connection configuration when tests fail
- Reference README.md for detailed architectural guidance (615 lines, 21KB comprehensive guide)
- Reference docs/PGOCaptureTest.md for PGO test specifics

**File Organization**:
- Group PGO-related components in `*/PGO/` subdirectories
- Place direct EGM operations in `Controllers/Egm/`
- Place GGA platform constants in `Constants/GGA/`
- Follow existing patterns for consistency

**When Searching**:
- Use `grep` for finding implementations (e.g., `grep -r "class.*Controller" Tests/Controllers/`)
- Check README.md first - it's comprehensive and well-maintained
- StatusDatabasePaths.cs is massive - search by property name
