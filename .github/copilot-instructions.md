# BugSweeper Common Studio Video Template - Copilot Instructions

## Repository Overview

**BugSweeper** is an automated testing framework for Electronic Gaming Machines (EGMs), providing NUnit-based testing infrastructure for video gaming content. The repository contains a C# .NET 8.0 test project (~3,000 lines of code, ~1.1MB size) that facilitates automated test creation and execution on EGM hardware. This is a template repository designed to be forked for specific game testing projects.

### Domain Context

- **EGM**: Electronic Gaming Machine (slot machine/video gaming hardware)
- **UTP**: Universal Test Protocol (remote control interface for EGMs)
- **GGA**: Global Gaming Assets

### Key Technologies

.NET 8.0, C# (implicit usings, nullable types, primary constructors), NUnit 4.x, BugSweeper framework (internal NuGet), Windows x64 runtime.

### Library Preference

**IMPORTANT**: Always prefer UTP over EgmClientsLite for game interaction and control:
- **UTP**: Primary interface for all game operations (preferred)
- **EgmClientsLite**: Only use when UTP cannot accomplish the task or for direct EGM hardware operations
- When implementing new features, check if UTP-based Facades/Controllers exist, then create them if possible, before resorting to EgmClientsLite

### Main Libraries Overview

#### **UTP**

**Purpose**: UTP is the primary remote control interface for game interaction and testing. It provides a standardized protocol for communicating with game builds.

**Capabilities**:
- Game control (e.g., Start games, place bets, trigger features)
- State inspection (e.g., Read game status, bank balances, free game counts)
- Module interaction (e.g., Access StatusDatabase, buttons, screenshots, game rules)
- Feature testing (e.g., Gamble, re-spin, attract mode, language selection)
- Custom modules: New UTP modules can be created to test game-specific features and functionality

**Architecture**:
- **Facades**: Wrap UTP modules (e.g., `ButtonsFacade`, `StatusDatabaseFacade`, `ScreenshotFacade`) - inherit from `ModuleFacadeBase`
- **Controllers**: Orchestrate game features using UTP facades (e.g., `GameCycleController`, `CashInController`, `LanguageMenuController`)
- **Providers**: Query StatusDatabase paths for game state (e.g., `GameStatusProvider`, `BankStatusProvider`) - inherit from `StatusDatabaseProviderBase`

**When to Use**: Default choice for all game interaction, state reading, feature testing, and automation workflows. Use UTP whenever possible.

#### **EgmClientsLite**

**Purpose**: Direct interface to EGM hardware for low-level operations that UTP cannot perform.

**Capabilities**:
- Direct EGM hardware control
- Platform-specific operations
- Legacy functionality not exposed through UTP
- Low-level device interaction

**Architecture**:
- **Controllers/Egm**: Direct EGM operations (e.g., `EgmConfigurationController`, `EgmLanguageController`)
- **Extensions/Egm**: Extension methods for EGM-specific functionality

**When to Use**: Only when UTP-based approaches are insufficient or when direct EGM hardware access is required. Before using EgmClientsLite, verify that UTP cannot accomplish the task and check if a UTP-based Facade/Controller can be created.

**Key Differences**:
- **UTP**: Protocol-based, game-focused, preferred for testing
- **EgmClientsLite**: Hardware-focused, platform-specific, use sparingly
- **Connection**: UTP requires network connection to game; EgmClientsLite requires physical/virtual EGM hardware connection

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

## Project Architecture

### Repository Structure

```
├── .github/workflows/     # CI workflows
├── docs/                  # Documentation
├── Images/                # Repository images
├── Tests/                 # Main test project - test files and supporting architecture
│   ├── Builders/                     # Fluent builders for test setup
│   ├── Configuration/                # Test configuration models
│   ├── Constants/GGA/                # GGA platform constants
│   ├── Controllers/                  # Domain feature orchestration
│   │   ├── Egm/                      # Direct EGM operations
│   │   └── *.cs                      # UTP-based controllers
│   ├── Extensions/Egm/               # EGM extension methods
│   ├── Facades/                      # UTP module wrappers, inherit from ModuleFacadeBase
│   ├── Interfaces/                   # Interface definitions
│   ├── Models/                       # DTOs
│   ├── Orchestrators/                # Multi-step test workflows
│   ├── Providers/                    # Read-only data access, inherit from StatusDatabaseProviderBase
│   │   └── StatusDatabase/           # StatusDatabase query providers
│   ├── Services/                     # Stateless business logic
│   ├── Utilities/                    # Helper classes
│   │   └── UtpCommonStudio/          # UTP command extensions
│   ├── Validators/                   # Validation logic
│   ├── ExampleTests.cs               # Reference implementation
│   ├── appsettings.json              # EGM & UTP connection settings
│   ├── egm_configuration.yml         # Test themes, games, denominations
│   ├── GlobalUsings.cs               # Imports only: global using NUnit.Framework;
│   ├── GlobalSuppressions.cs         # Assembly-level CA1416 suppressions (System.Drawing, win-x64)
│   ├── Program.cs                    # NUnitLite console runner entry point
│   └── Tests.csproj                  # .NET 8.0 console app, win-x64 runtime
├── BugSweeper.sln         # Solution file
├── nuget.config           # NuGet sources (CRITICAL: internal sources required)
├── .editorconfig          # Code style settings
└── README.md              # Comprehensive documentation
```

### Namespace Conventions

- **Components**: `Tests.<Category>[.<SubCategory>]` — e.g., `Tests.Facades`, `Tests.Controllers`, `Tests.Providers.StatusDatabase`
- **Root-level test files**: `Tests` namespace
- `GlobalUsings.cs` imports only `global using NUnit.Framework;` — all other namespaces use per-file using directives inside the namespace

### Common Using Directives (Per-File)

Since `GlobalUsings.cs` only imports `NUnit.Framework`, every new file needs explicit `using` directives **inside** the namespace. The typical directives by component type.

**CRITICAL — Namespace + relative usings**: Every file declares a fully-qualified namespace starting with `Tests.` (e.g., `namespace Tests.Controllers;`). The `using` directives are then **relative** to the `Tests` root — for example, `using Constants.GGA;` resolves to `Tests.Constants.GGA` because the file is already inside the `Tests.*` namespace tree. **Never** write `using Tests.Constants.GGA;` (causes CS0426 because `Tests` resolves to a class, not the namespace).

**Test files** (`Tests/*.cs`):
```csharp
namespace Tests;

using BugSweeper.Tests;              // EgmTestBase base class
using Constants.GGA;                 // ButtonNames, StatusDatabasePaths, FeatureTypes
using Controllers;                   // All controllers
using Facades;                       // All facades
using Providers.StatusDatabase;      // All StatusDatabase providers
using Services;                      // UtpCommandService
```

**When creating a new component file alongside a test**: Ensure the test file's `using` directives cover the namespace of ANY newly created file. The test must reference the **exact class name** from the new file — not a name from documentation examples. After creating both files, verify the class name is consistent before outputting.

**Providers** (`Providers/StatusDatabase/*.cs`):
```csharp
namespace Tests.Providers.StatusDatabase;

using Constants.GGA;                 // StatusDatabasePaths
using Facades;                       // StatusDatabaseFacade
using System.Text.Json.Nodes;        // When handling JSON collections (JsonNode, JsonArray, JsonObject)
```

**Controllers** (`Controllers/*.cs`):
```csharp
namespace Tests.Controllers;

using Constants.GGA;                 // ButtonNames, StatusDatabasePaths
using Facades;                       // ButtonsFacade, other facades
```

**Rules**:
- Always include `using Constants.GGA;` in any file that references `StatusDatabasePaths`, `ButtonNames`, `FeatureTypes`, or `PhysicalButtonIds`
- Always include `using System.Text.Json.Nodes;` when the file uses `JsonNode`, `JsonArray`, `JsonObject`, or `JsonValue`
- Omit unused directives — only include what the file actually references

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
- Contains connection settings only (PGO settings are in `Configuration/PGO/PgoSettings.json`)
- Copied to output directory as `PreserveNewest`

**egm_configuration.yml** (Tests/):
- Defines test themes, games, and denomination configurations
- YAML format with Themes → Games → Denominations hierarchy
- See docs/PGOCaptureTest.md and README.md for detailed format

**.editorconfig**:
- Enforces coding standards: file-scoped namespaces, `var` usage, UTF-8 strings, using directives inside namespace
- CRLF line endings, 4-space indents for C#, 2-space for YAML/JSON
- Max line length: 80 characters (ReSharper rule)
- Private field naming: camelCase **without** underscore prefix (e.g., `attractFacade`, not `_attractFacade`)
- Private constants naming: PascalCase (e.g., `EmulateButtonPressByNameCmd`)
- Private static readonly naming: PascalCase
- Braces required for all control flow statements (`if`, `for`, `foreach`, `while`)

**Tests/Configuration/PGO/PgoSettings.json**:
- PGO-specific configuration: screenshot directories, snippet directory, game type, enabled languages, paytable descriptors
- `PaytableDescriptors`: Maps AVV IDs to short filename descriptors (e.g., `"AVV071064": "5R80C"`). Validated at test startup — every AVV must be enabled in the game
- Loaded by `PGOCaptureTest.cs` via `ConfigurationBuilder`
- Copied to output directory as `PreserveNewest`

**Tests/Configuration/PGO/PGOSettings.cs**:
- Record type with `required init` properties: `EgmConfigurationFilePath`, `EnabledLanguages`, `GameType`, `ScreenshotsDirectory`, `SnippetDirectory`, `PaytableDescriptors`

**Tests/Configuration/PGO/pgo_egm_configuration.yml**:
- PGO-specific game/denomination configurations (same YAML format as `egm_configuration.yml`)

### Architectural Patterns (Detailed)

**Base Classes** (inherit from BugSweeper framework):
- `EgmTestBase`: All test classes inherit from this. Provides `Egm` (direct EGM control API), `Utp` (UTP client), and `CancellationToken`.
- `ModuleFacadeBase`: All facades inherit from this. Requires `IUtpCommandService`, exposes `ModuleName` property.
- `StatusDatabaseProviderBase`: Providers querying StatusDatabase inherit from this. Provides typed value retrieval methods.

**Pattern Usage**:
1. **Facades** (`Facades/`): Wrap UTP modules. Implement `IModuleFacade`. Examples: `ButtonsFacade`, `StatusDatabaseFacade`, `SaeFacade`, `GameRulesFacade`, `ScreenshotFacade`, `GameSpeedFacade`, `GGAInfoFacade`, `AttractFacade`, `SelfPlayFacade`, `MptFacade`, `UtpControllerFacade`.

2. **Controllers** (`Controllers/`): Coordinate facades/services for domain features. Examples:
   - Game controllers: `GameCycleController`, `DenomController`, `SnippetController`, `GambleController`, `GameSpeedController`, `ReSpinController`, `GameFeatureController`, `GameRulesController`, `WheelBonusController`
   - Money controllers: `CashInController`, `CashoutController`
   - Language: `LanguageMenuController`
   - `Controllers/Egm/`: `EgmConfigurationController`, `EgmLanguageController`

3. **Providers** (`Providers/`): Read-only data access. Implement `IProvider`. Many inherit from `StatusDatabaseProviderBase`.
   - `Providers/StatusDatabase/`: `GameStatusProvider`, `GameFlowStatusProvider`, `GambleStatusProvider`, `WinCountingStatusProvider`, `BankStatusProvider`, `FreeGameStatusProvider`, `GameRulesStatusProvider`, `ConfigurationStatusProvider`
   - `Providers/`: `GameInfoProvider`, `PaytableProvider`

4. **Services** (`Services/`): Stateless business logic. Core: `UtpCommandService`.
   - `Services/PGO/`: PGO screenshot capture pipeline — `PGOScreenshotService`, `PGODirectoryService`, `PGOScreenshotFileNameService`, `BaseGameScreenshotService`, `BonusGameScreenshotService`, `GameRulesScreenshotService`, `BannerAttachmentService`, `ReelWaitService`, `EgmScreenshotCapture`, `UtpScreenshotCapture`

5. **Orchestrators** (`Orchestrators/`): Multi-step workflows. Example: `GameplayOrchestrator`.
   - `Orchestrators/PGO/`: `PGOTestOrchestrator` — coordinates full PGO capture workflow (language iteration, denomination selection, snippet processing, screenshot capture)

6. **Builders** (`Builders/`): Fluent object construction. Example: `PGOTestOrchestratorBuilder`.
   - Uses private record types (`PGOFacades`, `PGOProviders`, `PGOControllers`, etc.) to group related dependencies
   - `BuildAsync()` method constructs the full dependency graph, validates configuration, and returns the orchestrator

7. **Validators** (`Validators/`): `ReelsValidator`, `MatrixValidator`.

### Important Constants & Utilities

**Constants/GGA/StatusDatabasePaths.cs** (723 lines, ~40KB):
- Contains hundreds of constant paths for querying game status via StatusDatabase
- Pattern: `public const string PropertyName = $"{Base}.PropertyPath";`
- **CRITICAL — Nested class structure**: All constants live inside nested static classes (e.g., `GameStatus`, `BankStatus`, `ConfigurationStatus`). There are **no top-level constants** directly on `StatusDatabasePaths`. Always qualify with the nested class: `StatusDatabasePaths.GameStatus.ChangeDenomInProgress`, NOT `StatusDatabasePaths.ChangeDenomInProgress` (CS0117).
- **Referencing**: See docs/StatusDatabasePaths.md for the full nested-class quick-reference table and guidance on how to leverage these paths.

**Constants/GGA/ButtonNames.cs**:
- Hierarchical static classes: `GameplayButtons`, `GambleButtons`, `CashInButtons`, `CashoutButtons`, `GameRulesButtons`, `LanguageButtons`, `DenomButtons`
- Standard button name constants for UTP button commands (e.g., `ButtonNames.GameplayButtons.StartGame`)
- Dynamic methods: `GetLanguageButtonName(flag)` → `"LanguageEn"`, `GetDenomButtonName(index)` → `"Denom1"`

**Constants/GGA/FeatureTypes.cs**:
- String constants for game feature types returned by `GameFlowStatus.RunningFeatures`
- Values: `BaseGame`, `FreeGame`, `ReSpinFeature`, `WheelBonus`
- Used by `GameFlowStatusProvider` and `GameFeatureController` to identify active features

**Constants/GGA/PhysicalButtonIds.cs**:
- Integer IDs for hardware button presses, organized in classes mirroring `ButtonNames` structure
- Used by `ButtonsFacade.EmulatePhysicalButtonPressByIdAsync(int buttonId)` for direct hardware button simulation

**Constants/LanguageCodes.cs**:
- Language code definitions (e.g., `"en-US"`, `"es-ES"`) and `AllCodes` list
- 14 supported languages: Bulgarian, Czech, English (AU/US), Spanish, French (CA/FR), Icelandic, Portuguese (BR/PT), Romanian, Serbian Latin, Ukrainian, Chinese

**Utilities/AutomationCommandExtensions.cs**:
- Extension methods for parsing UTP responses: `GetBooleanResult()`, `GetJsonNodeResult()`, `GetStringResult()`, `GetStringArrayResult()`, `GetImageArrayResult()`, `GetFirstParameterValue()`, `IsErrorResponse()`

**Utilities/SnippetXmlParser.cs**:
- Static utility for parsing snippet XML files: `ParseSnippetName()`, `ParseXmlFile()`, `LoadSnippetData()`, `GetBonusReelsFromXml()`

**Utilities/MptResponseParser.cs**:
- Static utility: `ParseReelStateBools(string response)` — parses MPT reel state into `List<bool>`

**Utilities/PGO/PGOImageProcessor.cs**:
- Static utility for image manipulation: `ResizeImageHeight()`, `ResizeImageToWidth()`, `CombineImagesVertically()`

**Extensions/AscentEgmExtensions.cs**:
- Extension methods for `AscentEgm` class
- `AddCreditsAndBypassStartingChooser()`: Adds credits and handles automatic chooser menu bypass

**Interfaces/IScreenshotCapture.cs**:
- Strategy interface: `Task<Image[]> CaptureAsync()` — abstracts screenshot capture mechanism
- Implementations: `UtpScreenshotCapture` (preferred, uses `ScreenshotFacade`) and `EgmScreenshotCapture` (fallback, uses direct EGM API)
- `PGOTestOrchestratorBuilder` selects the implementation based on available UTP version

**Interfaces/IPaytableConfiguration.cs**:
- Strategy interface: `Task<List<string>> GetEnabledPaytablesAsync()` — abstracts paytable retrieval
- Implementations: `UtpPaytableConfiguration` (preferred, uses `ConfigurationStatusProvider`) and `EgmPaytableConfiguration` (fallback, uses direct EGM API)

### Test Files

- **Tests/ExampleTests.cs** (namespace: `Tests`): Reference implementation for writing new tests
- **Tests/AttractTests.cs** (namespace: `Tests`): Attract mode testing
- **Tests/PGOCaptureTest.cs** (namespace: `Tests`): PGO screenshot capture for regulatory submission

## Development Workflow

### Making Changes

1. **Identify the Component**: Determine which architectural pattern applies (Facade, Controller, Provider, etc.)
2. **Choose Library**: Prefer UTP-based implementations (Facades, Controllers, Providers) over EgmClientsLite. Only use EgmClientsLite when UTP cannot accomplish the task
3. **Locate Dependencies**: Find the corresponding base class and required interfaces. Use semantic search to find implementation patterns for similar components
4. **Implement Code**: Follow C# Coding Standards section above - use C# 14 features, nullable reference types, pattern matching, file-scoped namespaces, proper naming conventions. XML documentation required for all public APIs
5. **Write Tests**: Inherit from `EgmTestBase`, use `[TestFixture]` and `[Test]` attributes, follow Arrange-Act-Assert pattern. See ExampleTests.cs for reference
6. **Validate Locally**: Check assembly references, run tests to validate changes

### Choosing the Right Pattern (For New Code)

- **Need to wrap or simplify a UTP module?**    → Create or extend a **Facade** inheriting from `ModuleFacadeBase`.
- **Need to orchestrate a game feature or flow (e.g., game cycle, cash-in)?**    → Create or extend a **Controller** (UTP-based where possible).
- **Need to read game or bank state (no side effects)?**    → Create a **Provider** inheriting from `StatusDatabaseProviderBase`.
- **Need a multi-step workflow that coordinates several Controllers/Facades?**  → Use an **Orchestrator**.
- **Need reusable business logic with no external state?**  → Use a **Service**.

### C# Coding Standards

**Language Features**:
- Always use latest C# features (currently C# 14)
- Use pattern matching and switch expressions wherever possible
- Use `nameof` instead of string literals when referring to member names
- Prefer file-scoped namespace declarations
- Using directives must be placed **inside** the namespace (enforced by `.editorconfig` as warning)

**Nullable Reference Types**:
- Declare variables non-nullable, and check for `null` at entry points
- Always use `is null` or `is not null` instead of `== null` or `!= null`
- Trust the C# null annotations - don't add null checks when the type system says a value cannot be null
- Fields assigned in `[SetUp]` use `= null!` to satisfy nullable analysis (e.g., `private AttractFacade attractFacade = null!;`)

**Naming & Formatting**:
- PascalCase for component names, method names, and public members
- camelCase **without** underscore prefix for private fields (per `.editorconfig`) — e.g., `attractFacade`, not `_attractFacade`
- PascalCase for private constants (per `.editorconfig`) — e.g., `EmulateButtonPressByNameCmd`
- Prefix interface names with "I" (e.g., `IModuleFacade`)
- Apply code-formatting style defined in `.editorconfig`
- Insert a newline before the opening curly brace of any code block
- Max line length: 80 characters

**Testing (NUnit 4.x)**:
- Use `[TestFixture]` for test classes, `[Test]` for test methods
- Follow Arrange-Act-Assert (AAA) pattern but do NOT emit "Act", "Arrange" or "Assert" comments in test methods
- Name tests using pattern: `MethodName_Scenario_ExpectedBehavior` or copy existing style in nearby files
- Use `[SetUp]` and `[TearDown]` for per-test setup/cleanup, `[OneTimeSetUp]` and `[OneTimeTearDown]` for per-class setup/cleanup
- Data-driven tests: Use `[TestCase]` for inline data, `[TestCaseSource]` for programmatic data, `[Values]`/`[ValueSource]` for parameter combinations
- Assertions: Prefer `Assert.That` with constraint model (e.g., `Is.EqualTo`, `Contains.Item`, `Is.Null`), use `Assert.Throws<T>` for exceptions
- Test organization: Use `[Category("CategoryName")]` for grouping, `[Order]` for execution sequence, `[Ignore("Reason")]` to skip tests
- Keep tests focused on single behaviors, make tests independent and idempotent
- Always include test cases for critical paths and handle edge cases
- Use `[Explicit]` for tests requiring manual invocation (e.g., EGM configuration, PGO capture — need specific hardware/setup)
- Use `[TestCaseSource]` with YAML configuration files to generate data-driven test cases (see `PGOCaptureTest.cs`)
- Wrap `[TearDown]` cleanup in try-catch to prevent teardown failures from masking test failures — log via `TestContext.Out.WriteLine` inside catch
- Use early assertions in `[SetUp]` or test preamble to fail fast with descriptive messages before entering workflows

**Documentation**:
- XML doc comments required for all public APIs
- Include `<example>` and `<code>` documentation where applicable
- Write clear comments explaining design decisions, not just what code does

## Async & Polling Patterns

**Async Conventions**:
- All I/O operations use async/await
- Methods accept `CancellationToken` parameter (typically `ct = default`)
- Async methods: Suffix with `Async`

**Polling / Waiting Patterns**:
- **NEVER write an unbounded `while (true)` or `while (!condition)` loop** to wait for EGM state changes. An unbounded loop will hang indefinitely if the condition is never met and the only recovery is killing the process.
- The canonical bounded-poll pattern (from `Tests/AttractTests.cs` → `WaitForAttractState()`) is:
  1. Declare two `private const int` fields — a timeout (e.g., `XxxTimeoutMs = 5000`) and a poll interval (e.g., `XxxPollIntervalMs = 200`).
  2. Create a linked token source in the helper: `using var cts = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken); cts.CancelAfter(timeoutMs);`
  3. Loop on `!cts.Token.IsCancellationRequested`, check condition, then `await Task.Delay(pollIntervalMs, cts.Token)`.
  4. Catch `OperationCanceledException` and `return false`.
  5. The helper returns `Task<bool>`; the test asserts `Assert.That(reached, Is.True, "descriptive timeout message")`.
- This pattern also enables partial diagnostic output: log the last observed value before returning `false`, so failures show what was actually seen.

**Handling Stuck / Blocked EGM State (e.g., waiting for player acknowledgement)**:

Some game transitions — most commonly the entry into a free game feature — require the player to press a button (typically **Repeat Bet / Start Game**) to dismiss an intermediate screen (e.g., a "You have won X free games!" banner or a feature chooser) before the game advances. If a polling loop times out waiting for a condition that should have been reached (such as `FreeGameStatusProvider.GetNumSpinsAsync() > 0`), the EGM is likely blocked on one of these screens.

**Pattern for unblocking**:
1. Take a diagnostic screenshot via `ScreenshotFacade` immediately before asserting timeout, so the agent (or a human reviewer) can see exactly what the EGM is showing.
2. Press `ButtonNames.GameplayButtons.StartGame` via `ButtonsFacade` to advance past the blocked screen.
3. Resume polling for the original condition.

**Code template** (insert in the `[SetUp]` or in the wait helper, after the first failed poll pass):
```csharp
// Capture diagnostic screenshot to show what the EGM is currently displaying
var diagnosticScreenshots = await screenshotFacade.GetScreenshotsAsync();
TestContext.Out.WriteLine($"[Diagnostics] EGM screenshot count: {diagnosticScreenshots.Length}. Attempting to advance with StartGame button.");

// Press StartGame / Repeat Bet to dismiss any intermediate acknowledgement screen
await buttonsFacade.EmulateButtonPressByNameAsync(ButtonNames.GameplayButtons.StartGame);
await Task.Delay(500, CancellationToken); // brief settle delay

// Then resume the bounded-poll loop for the target condition
```

**Key rules**:
- Only attempt the button-press unblock **after** at least one full polling window has passed without the condition being met. Do not press blindly on the first iteration.
- After pressing the button, **reset the timeout** so the polling window is measured from the press, not from the original start.
- Log a `TestContext.Out.WriteLine` message every time the unblock button is pressed so test output records the recovery attempt.
- `ButtonNames.GameplayButtons.StartGame` (`"StartGame"`) is the correct constant for the Repeat Bet / Start Game / Continue button. Do **not** hard-code the string `"StartGame"` directly — always use the constant.

## EGM Gameplay Behavior

This section describes how the EGM behaves during common test scenarios. Tests must account for these state transitions and blocking screens.

### Game State Flow

The EGM progresses through states in this general order:

```
Idle / Attract → Credit Insertion → [Denom Selection Popup] → Active Play Mode → Game Cycle → [Feature Handling] → [Win Counting] → Active Play Mode → ...
```

Brackets indicate conditional states that only occur under specific circumstances.

### Credit Insertion

- **Zero balance + multi-denomination config**: When credits are added to a machine with zero credits, the EGM displays a **forced denomination selection popup** before entering Active Play Mode. The popup is detected via `PopUpStatus.OpenPopUps` (see **Detecting Popup Visibility** below). The game blocks until the player selects a denomination via `ButtonNames.DenomButtons.GetDenomButtonName(index)`.
- **Non-zero balance**: Credits are added silently. No popup appears. The game remains in Active Play Mode.
- **After cashout**: Cashing out returns the machine to zero balance. The next credit insertion triggers the denomination selection popup again.

### Denomination Selection Popup

- **Trigger**: Credit insertion at zero balance on multi-denom configurations. Popup is also shown when selecting the change denom button. Popup is forced to be shown the first time credits are entered for a session. Subsequent credit insertions may or may not trigger the popup depending on game configuration and state.
- **Detection**: Read `StatusDatabasePaths.PopUpStatus.OpenPopUps` — a `JsonArray` of `JsonObject` elements. Each element has a `"Name"` property containing the popup identifier (e.g., `"DenomForcedSelectionPopUp"`).
- **Dismissal**: Press a denomination button — e.g., `ButtonNames.DenomButtons.GetDenomButtonName(1)` for the first denomination.
- **Post-selection state**: `StatusDatabasePaths.GameStatus.InActivePlayMode` becomes `true`. Credits are now playable.
- **Blocking**: While the popup is visible, game cycles cannot be initiated.

### Game Cycle

- **Initiation**: Via `ButtonNames.GameplayButtons.StartGame` button press or `SelfPlayFacade.StartSingleGameAsync()`.
- **Phases**: Bet placement → reel spin → outcome evaluation → feature triggers → win counting.
- **Detection**: `StatusDatabasePaths.GameStatus.GameCycleActive` is `true` during a cycle.
- **Completion**: Game returns to idle/active-play state. `GameCycleActive` becomes `false`.

### Feature Handling

Features are detected via `GameFlowStatusProvider.GetRunningFeaturesTypeAsync()`, which reads `StatusDatabasePaths.GameFlowStatus.RunningFeatures` — a `JsonArray` of `JsonObject` elements with a `"Type"` property. Feature type constants are in `FeatureTypes.cs`:

- `FeatureTypes.BaseGame` — standard base game
- `FeatureTypes.FreeGame` — free spins feature
- `FeatureTypes.ReSpinFeature` — re-spin feature
- `FeatureTypes.WheelBonus` — wheel bonus feature

**Handling order in `GameFeatureController`**: ReSpin → WheelBonus → Gamble. Each feature may present an intermediate screen requiring a button press to advance.

### Intermediate Acknowledgement Screens

Many EGM state transitions display announcement/award screens that **block progression** until the player presses a button:
- Free game award banners ("You have won X free games!")
- Feature chooser menus
- Bonus outcome screens
- Denomination selection confirmations

The **StartGame button** (`ButtonNames.GameplayButtons.StartGame`) serves a **dual purpose**: it starts game rounds AND dismisses intermediate screens. Tests should account for these blockers in polling loops using the unblock pattern described in **Handling Stuck / Blocked EGM State** above.

### Win Counting

- After a winning game cycle, the EGM enters a win-counting phase.
- `WinCountingStatusProvider.GetWinRollupStatusAsync()` returns `"Counting"` during rollup or `"Idle"` when complete.
- The gamble feature is only accessible during/after counting (`"Counting"` or `"Idle"`).
- Use `WinCountingStatusProvider.IsWinRollupIdleAsync()` to wait for counting to finish.

### Cashout Flow

1. `CashoutController.PressCashoutButtonAsync()` initiates cashout.
2. If `ConfigurationStatusProvider.IsCashoutConfirmRequiredAsync()` returns `true`, a confirmation step is needed: `CashoutController.PressConfirmCashoutButtonAsync()`.
3. After cashout completes, the credit balance returns to zero.
4. The game may enter Attract mode if no further interaction occurs.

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
5. **Extend before creating**: If a test needs a multi-step workflow (e.g., cashout + confirm + wait-for-zero), check whether an existing controller already covers part of the flow. Extend that controller with the complete workflow rather than inlining logic in the test as a private helper

**Adding a Provider**:
1. Create in `Providers/` or `Providers/StatusDatabase/`, implement `IProvider`
2. For StatusDatabase queries: inherit from `StatusDatabaseProviderBase`
3. Use primary constructor for dependencies
4. Use `GetStatusValueAsync<T>()` for typed retrieval
5. Add XML documentation
6. **One module per provider**: Each StatusDatabase provider maps to exactly one `StatusDatabasePaths` nested class. Add new methods to the existing provider for that module rather than creating a new provider that mixes paths from multiple modules

**Adding a Service**:
1. Create in `Services/`
2. Keep stateless when possible
3. Define interface in `Interfaces/` if needed
4. Use primary constructor
5. Add XML documentation

**Adding a Test**:
1. Create test class in `Tests/`
2. Inherit from `EgmTestBase`
3. Add XML documentation
4. **Reuse over duplication**: Before writing a private helper method in a test, check if the logic belongs in an existing controller, provider, or orchestrator. Polling helpers that wait for a specific EGM state (e.g., waiting for a popup, waiting for zero balance, waiting for active play mode) should live in the relevant provider or controller so other tests can reuse them
5. **Extract common preconditions**: If a test preamble (e.g., "ensure zero balance by cashing out") appears in multiple tests, extract it into a controller method or a shared setup helper rather than duplicating it across test classes

## When Writing Tests (Code-First Rule)

**Read before asking.** Every question about a constructor signature, method signature, return type, field naming convention, or StatusDatabase path constant MUST be answered by reading the relevant source file — NOT by asking the user. Ask questions only for things that cannot be determined from the codebase at all.

### MANDATORY Pre-Flight: Component Type References

**Before referencing ANY Provider, Controller, Facade, or Service class** in generated code, you MUST:
1. Call `file_search` with the class name to confirm the `.cs` file exists in the project.
2. If the file does NOT exist and you are creating it, ensure ALL consumer files (tests, controllers, etc.) reference the **exact class name** you chose for the new file — not a name from documentation examples.
3. If creating both a new component AND a new consumer file, verify the class name is identical across both files before outputting.

**File references in this document may be aspirational or illustrative.** Before using any file path or class name from these instructions, verify it exists via `file_search` or `list_dir`. If a referenced file doesn't exist, create it with the appropriate naming convention — do NOT assume the exact name in the instructions is correct.

### MANDATORY Pre-Flight: StatusDatabase Path References

**Before writing ANY `StatusDatabasePaths.*` reference**, you MUST perform these steps in order:

1. Call `grep_search` with the property name (e.g. `ChangeDenomInProgress`) scoped to `Tests/Constants/GGA/StatusDatabasePaths.cs`.
2. Read the returned line to identify the enclosing nested class (e.g. `public static class GameStatus`).
3. Only then emit the fully-qualified reference (e.g. `StatusDatabasePaths.GameStatus.ChangeDenomInProgress`).

**There is no exception to this rule.** If you have not performed steps 1–2, you MUST NOT emit the reference. A flat reference like `StatusDatabasePaths.ChangeDenomInProgress` will always produce CS0117 and is proof that the file was not read.

**After `grep_search` returns a match at line N**, call `read_file` from line N-20 to N to find the `public static class XxxStatus` declaration that encloses it. The class name on the grep match line alone may be insufficient — the enclosing class declaration is what you need.

### Before writing any test, always read:

| What you need | Where to read it |
|---|---|
| Constructor parameters for any class | The `.cs` file for that class (primary constructor declaration) |
| Method signatures and return types | The `.cs` file where the method is declared |
| StatusDatabase path constants | `Tests/Constants/GGA/StatusDatabasePaths.cs` |
| Field naming convention | Any existing test file (e.g., `Tests/AttractTests.cs`) — fields use camelCase, no underscore prefix |
| SetUp wiring pattern | Any existing test file's `[SetUp]` method |
| How orchestrators/controllers are composed | `Tests/Builders/PGO/PGOTestOrchestratorBuilder.cs` |
| Existing service patterns for free game / bonus flows | `Tests/Services/PGO/BonusGameScreenshotService.cs` |
| Global usings (what is already in scope) | `Tests/GlobalUsings.cs` |
| JSON collection handling patterns (JsonArray, JsonObject) | `Tests/Providers/StatusDatabase/ConfigurationStatusProvider.cs` and `Tests/Providers/StatusDatabase/GameFlowStatusProvider.cs` |

### Things you CAN infer from code without asking:

- **Constructor signatures** — read the file, look at the primary constructor
- **Method return types** — read the file, look at the method declaration
- **`GetStatusValueAsync<T>` type parameter** — read the property type in `FreeGameStatusProvider` etc.
- **`StatusDatabaseFacade.GetStatusValueAsync` overload** — takes `(string path, string propertyName)`; propertyName is the substring after the last dot
- **`StatusDatabasePaths` nested classes** — STOP. Do NOT write any reference until you have called `grep_search` on `StatusDatabasePaths.cs` for that exact property name and confirmed its enclosing nested class from the result. Guessing the nested class always produces CS0117. The file MUST be searched — no exceptions.
- **`ScreenshotFacade.GetScreenshotsAsync` return type** — `Task<Image[]>` (read the file)
- **Field naming style** — camelCase, no underscore (enforced by `.editorconfig`, visible in `AttractTests.cs`)
- **Platform annotation** — `System.Drawing.Image` requires `[SupportedOSPlatform("windows")]` (the project targets win-x64 only, so annotate the test class)
- **`TestContext.Out.WriteLine`** not `TestContext.WriteLine` (NUnit 4 API)
- **`GameplayOrchestrator` constructor** — read `GameplayOrchestrator.cs`: takes `(GameCycleController, SnippetController, GameFeatureController, CashInController, GameStatusProvider, GameFlowStatusProvider)`
- **`GameFeatureController` constructor** — read `GameFeatureController.cs`: takes `(GambleController, ReSpinController, WheelBonusController)`
- **`GambleController` constructor** — read `GambleController.cs`: takes `(GameSpeedController, ButtonsFacade, GambleStatusProvider, WinCountingStatusProvider)`
- **`ReSpinController` constructor** — read `ReSpinController.cs`: takes `(ButtonsFacade, GameFlowStatusProvider)`
- **`WheelBonusController` constructor** — read `WheelBonusController.cs`: takes `(ButtonsFacade, GameFlowStatusProvider)`
- **`GameCycleController` constructor** — read `GameCycleController.cs`: takes `(GameFlowStatusProvider, ButtonsFacade, SelfPlayFacade)`
- **`CashInController` constructor** — read `CashInController.cs`: takes `(ButtonsFacade)`
- **`SnippetController` constructor** — read `SnippetController.cs`: takes `(SaeFacade)`
- **`DenomController` constructor** — read `DenomController.cs`: takes `(PaytableProvider, IPaytableConfiguration, ButtonsFacade)`
- **`GameSpeedController` constructor** — read `GameSpeedController.cs`: takes `(GameSpeedFacade)`
- **`LanguageMenuController` constructor** — read `LanguageMenuController.cs`: takes `(ButtonsFacade)`
- **`GameRulesController` constructor** — read `GameRulesController.cs`: takes `(GameRulesFacade, ButtonsFacade)`

### Fixing CS0117 Errors for StatusDatabasePaths (Error-Recovery Rule)

**When a `StatusDatabasePaths.*` reference fails with CS0117**: Do NOT guess another nested class or fall back to hardcoded strings. Instead, `read_file` the 20 lines preceding the grep match to identify the actual enclosing class. The constant exists — the nested class qualifier is wrong. Hardcoded string paths are **never** an acceptable workaround.

### Hardcoded StatusDatabase Path Strings Are Prohibited

**NEVER use raw string paths** (e.g., `"GameStatus.ChangeDenomInProgress"`) when a constant exists in `StatusDatabasePaths.cs`. Raw strings bypass compile-time checking and make the code fragile. If a constant doesn't exist for a path you need, **add it** to `StatusDatabasePaths.cs` rather than hardcoding strings in the consumer.

### Detecting Popup Visibility (Canonical Pattern)

The canonical approach for detecting whether a popup is visible is to read `StatusDatabasePaths.PopUpStatus.OpenPopUps` and check whether it contains the popup name string provided by the user.

**`OpenPopUps` returns a `JsonArray` of `JsonObject` elements**, where each element has a `"Name"` property containing the popup identifier. Example response: `[{"Name":"DenomForcedSelectionPopUp"}]`.

**Correct pattern** (follows the same structure as `GameFlowStatusProvider.GetRunningFeaturesTypeAsync()` which parses `RunningFeatures` the same way):

```csharp
using System.Text.Json.Nodes;

private const string PopupName = "YourPopupNameHere";
private const string NameProperty = "Name";

public async Task<bool> IsPopupVisibleAsync()
{
    var openPopUps = await GetStatusValueAsync<JsonNode>(
        StatusDatabasePaths.PopUpStatus.OpenPopUps);

    if (openPopUps is JsonArray array)
    {
        return array.Any(item =>
        {
            var name = (item as JsonObject)
                ?[NameProperty]?.GetValue<string>();
            return string.Equals(
                name,
                PopupName,
                StringComparison.Ordinal);
        });
    }

    return false;
}
```

**Key rules**:
- Use `GetStatusValueAsync<JsonNode>` — **never** `<string>`. The path returns a `JsonArray`, and `<string>` will throw `InvalidCastException`.
- Each array element is a `JsonObject` with a `"Name"` property — do **not** compare the serialized JSON string. Extract the `"Name"` value via `(item as JsonObject)?["Name"]?.GetValue<string>()`.
- The popup name string is a **runtime value** produced by the game engine. It is not present in C# source. Always ask the user for the exact popup name before implementing.
- Do NOT use indirect signals like `ChangeDenomInProgress` or `IsGameSetupPresentationDone` as the **primary** detection method — use them only as supplementary checks if needed.

### Provider SRP: One Provider Per StatusDatabase Module

Each provider maps to **one StatusDatabase module** (one nested class in `StatusDatabasePaths`). A method querying a `GameStatus.*` path belongs in `GameStatusProvider`; a method querying `PopUpStatus.*` belongs in `PopUpStatusProvider`; a method querying `BankStatus.*` belongs in `BankStatusProvider`. Never create a new provider that queries paths from multiple StatusDatabase modules — place each method in the provider that owns that module. If the correct provider doesn't exist yet, create it named after the module (e.g., `PopUpStatusProvider` for `PopUpStatus.*` paths).

**Naming convention**: Provider class names MUST use the pattern `{StatusDatabaseNestedClassName}StatusProvider` — where `{StatusDatabaseNestedClassName}` is the exact name of the nested class in `StatusDatabasePaths` that the provider queries. Do NOT name providers after domain concepts, features, or abbreviations. For example, a provider querying `StatusDatabasePaths.GameStatus.*` paths must be named `GameStatusProvider`, NOT `DenomStatusProvider` or `PlayModeStatusProvider`. Before creating a new provider, verify: (1) the nested class name from `StatusDatabasePaths.cs`, and (2) whether a provider with that correct name already exists — if so, add the method to the existing provider instead of creating a new one.

### Provider Simplicity Guideline

A provider method should call `GetStatusValueAsync<T>()` with a single, known `StatusDatabasePaths` constant. If a provider method contains arrays of candidate paths, try/catch fallbacks, or multiple "strategy" branches, the design is wrong — go back and identify the correct single path from `StatusDatabasePaths.cs`.

### StatusDatabase Return Type Conventions

`GetStatusValueAsync<T>()` requires a type parameter that matches the StatusDatabase path's actual return type. Using the wrong type causes `InvalidCastException` or `InvalidOperationException` at runtime. The rules:

| Path type | Type parameter | Examples |
|---|---|---|
| Boolean scalars | `<bool>` | `GameCycleActive`, `InActivePlayMode`, `ChangeDenomInProgress`, `IsActive` |
| Integer scalars | `<int>` | `NumSpins`, `TotalSpins`, `NumSpinningReelslots` |
| String scalars | `<string>` | `DisplayState`, `Status` (WinCounting) |
| Long scalars | `<long>` | `PlayableMoney`, `TotalWin` |
| Collection / array paths | `<JsonNode>` then `if (result is JsonArray array)` | `OpenPopUps`, `RunningFeatures`, `SpinningReelSlots` |
| Nested object paths | `<JsonNode>` then `node["PropertyName"]` | `LanguageConfig`, `ServiceButtonConfig` |
| Typed array paths | `<JsonArray>` directly | `DenomInformationsConfig` |

**Mandatory rule**: Before choosing a type parameter, search existing providers for usage of the same or structurally similar StatusDatabase path. Key references:
- **JsonNode / JsonArray of objects**: `Tests/Providers/StatusDatabase/ConfigurationStatusProvider.cs` — `GetEnabledLanguagesAsync()`, `GetEnabledPaytablesAsync()`
- **JsonArray of objects with named property**: `Tests/Providers/StatusDatabase/GameFlowStatusProvider.cs` — `GetRunningFeaturesTypeAsync()` (extracts `"Type"` from each element)
- **Bool / int / string scalars**: `Tests/Providers/StatusDatabase/GameStatusProvider.cs`, `FreeGameStatusProvider.cs`, `GambleStatusProvider.cs`

**When a collection path returns `JsonObject` elements** (e.g., `OpenPopUps`, `RunningFeatures`), extract the named property from each element:
```csharp
var name = (item as JsonObject)?["PropertyName"]?.GetValue<string>();
```
Do **not** call `item?.GetValue<string>()` on a `JsonObject` — it throws `InvalidOperationException: The node must be of type 'JsonValue'`.

### Self-Check Before Outputting Generated Code

Before outputting any generated file that references `StatusDatabasePaths`, verify:
- [ ] Every `StatusDatabasePaths.*` reference was looked up via `grep_search` or `read_file` on `StatusDatabasePaths.cs` during this session.
- [ ] No reference uses a flat form (`StatusDatabasePaths.PropertyName`) — all are qualified with a nested class (`StatusDatabasePaths.NestedClass.PropertyName`).
- [ ] No provider uses hardcoded string paths when a constant exists in `StatusDatabasePaths.cs`.
- [ ] No provider contains arrays of candidate paths or multi-strategy fallbacks.

Before outputting any generated file that references components (Providers, Controllers, Facades, Services), also verify:
- [ ] Every class name referenced in the test file corresponds to either an **existing** file (confirmed via `file_search`) or a **newly created** file with that **exact** class name.
- [ ] If a new component was created, the consumer file's `using` directives include its namespace and reference its actual class name — not a hypothetical name from documentation.
- [ ] Class names are consistent across all generated files (e.g., if a provider is named `FooStatusProvider`, every consumer file must reference `FooStatusProvider` — not a variant like `FooBarStatusProvider`).

If any check fails, fix the code before outputting.

### The only things worth asking the user:

- **Snippet file names/paths** — these are game-specific artefacts that live outside the codebase
- **Business timeout values** — only if not already established by convention in existing tests
- **Ambiguous test intent** — only if the user's description is genuinely contradictory
- **Popup / menu name strings** — the string values emitted into `PopUpStatus.OpenPopUps` (and similar runtime list-valued paths) are produced at runtime by the game engine. They are **not** present anywhere in the C# source. Before writing any assertion that checks whether a specific string appears in `OpenPopUps` (e.g., `Contains("DenomSelection")`) you MUST ask the user: *"What popup name string does the EGM emit in `PopUpStatus.OpenPopUps` when this menu is open?"* Do not guess, do not assume the UI label matches a class name.

### Rule of thumb:

> If the answer is in a `.cs` file anywhere under `Tests/`, read that file. Do not ask.

### Testing & Validation

1. **Build Sequence**: `dotnet restore` → `dotnet build Tests --no-restore`
2. **Test Execution**: `dotnet run --project Tests -- [NUnit arguments]`
   - Requires UTP connection to game (default: localhost:5780 in appsettings.json)
   - Tests using EgmClientsLite also require EGM connection
   - Test failures may indicate missing/misconfigured UTP or EGM connection
   - CI only validates build, does not run tests

## Common Pitfalls & Workarounds

When suggesting fixes for build or test errors:
- If the error matches one of the **Known Issues & Solutions**, respond with that guidance instead of proposing code changes.
- Avoid suggesting code or configuration changes that conflict with the constraints listed in **Key Constraints** and **Known Issues & Solutions**.

### Critical Issues to Avoid

1. **Never attempt workarounds for NU1301 errors** - They indicate environment access issues, not code problems
2. **Node.js/npm not available** - This is expected; packages use .NET build system only
3. **Assembly Definition Errors** - Missing references cause compilation failures
4. **Runtime Identifier Changes** - Must remain win-x64 (games run on Windows only)

### Known Issues & Solutions

**NU1301 NuGet Error**:
- **Symptom**: `Resource temporarily unavailable (gears.insideigt.com:9099)`
- **Cause**: Internal NuGet server not accessible (network, VPN, authentication)
- **Resolution**: Must be on corporate network or use self-hosted runner with access. This is by design - external environments cannot build

**Test Connection Failures**:
- **Symptom**: Tests fail with connection/timeout errors
- **Cause**: No UTP connection available at configured address/port (appsettings.json), or EGM connection issues
- **Resolution**: First verify UTP connection settings in `appsettings.json`. All tests require an active UTP connection to the game. Some tests using EgmClientsLite also require EGM connection - normal in dev environments without EGM access

**Build Failures After Restore**:
- **Symptom**: Build fails even after successful restore
- **Cause**: Missing `--no-restore` flag on build command
- **Resolution**: Always use `dotnet build Tests --no-restore` (flag is required for correct incremental builds)

**Outdated NuGet Packages**:
- **Symptom**: Build errors or warnings about package compatibility
- **Cause**: NuGet packages are outdated
- **Resolution**: Run `dotnet list package --outdated` to check for updates, then `dotnet add package <PackageName>` to update specific packages

## Trust These Instructions

**IMPORTANT**: These instructions are comprehensive and validated. Only perform additional searches if:
- The information here is incomplete for your specific task
- You encounter errors not covered in the "Common Pitfalls" section  
- You need to examine specific code implementations not described here

The build process and environment requirements are well-defined and tested. Verify environment configuration first (appsettings.json, nuget.config) and reference existing working code patterns when implementing new components.