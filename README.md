# BugSweeper

Provide an automated testing framework to facilitate the creation of tests that automatically run on an EGM.

## Motivation

**BugSweeper** is the latest tool under development to tackle various issues in the gaming field. Built from the ground up using the latest industry standards like NUnit, it aims to provide an easy, trustworthy, and reliable means of testing games.

### Features

* Automated Testing: Run tests automatically on EGMs to ensure consistent and reliable results.
* NUnit Integration: Leverage the power of NUnit for robust and flexible test creation.
* Detailed Reporting: Generate comprehensive reports to help developers quickly identify and fix issues.
* Scalability: Easily extend the framework to support additional game types beyond poker.

---

## Table of Contents

- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Architectural Patterns](#architectural-patterns)
- [Core Components](#core-components)
- [Configuration](#configuration)
- [Creating Tests](#creating-tests)
- [Running Tests](#running-tests)
- [Contributing Guidelines](#contributing-guidelines)

---

## Getting Started

To get started with **BugSweeper**, follow these steps at our [Getting Started wiki page](https://github.com/igt-all/bugsweeper-template/wiki/Getting-Started)

---

## Project Structure

The project follows a clean, layered architecture with clear separation of concerns:

```
Tests/
├── Builders/               # Builder pattern implementations
├── Configurations/        # Configuration files
├── Constants/             # Constant values and enumerations
│   └── GGA/              # GGA platform constants
├── Controllers/           # High-level business logic and orchestration
│   └── Egm/              # Direct EGM control operations
├── Extensions/            # Extension methods for framework classes
│   └── Egm/              # EGM-specific extensions
├── Facades/               # Abstraction layer for UTP modules
├── Interfaces/            # Contract definitions
├── Models/                # Data transfer objects and domain models
├── Orchestrators/         # Complex multi-step test workflows
├── Providers/             # Data providers and accessors
│   └── StatusDatabase/   # StatusDatabase query providers
├── Services/              # Business logic and external integrations
├── Utilities/             # Helper classes and extensions
│   └── UtpCommonStudio/  # UTP command extensions
├── Validators/            # Validation logic
├── appsettings.json       # Application configuration
├── egm_configuration.yml  # EGM game configuration
├── ExampleTests.cs        # Sample tests demonstrating framework usage
└── Program.cs            # NUnitLite console runner entry point
```

---

## Architectural Patterns

This project follows industry-standard design patterns for maintainability, testability, and scalability:

### 1. **Facade Pattern**
   - **Location**: `Facades/`
   - **Purpose**: Provides simplified interfaces to complex UTP (Universal Test Platform) module interactions
   - **Responsibilities**:
     - Wraps UTP module commands with clean, intuitive APIs
     - Handles low-level communication details
     - Implements `IModuleFacade` marker interface
     - Inherits from `ModuleFacadeBase` for common functionality
   - **Examples**: `AttractFacade`, `ButtonsFacade`, `GameRulesFacade`, `StatusDatabaseFacade`, `ScreenshotFacade`, `SaeFacade`, `GameSpeedFacade`, `GGAInfoFacade`
   - **When to use**: When creating a new abstraction for a UTP module

### 2. **Controller Pattern**
   - **Location**: `Controllers/`
   - **Purpose**: Coordinates between facades, providers, and services to implement higher-level business logic
   - **Responsibilities**:
     - Orchestrates multiple facades and services
     - Implements complex game state management
     - Provides domain-specific APIs for tests
     - Contains reusable game control logic
   - **Examples**: 
     - **Game Control**: `GameCycleController`, `DenomController`, `CashoutController`, `CashInController`, `GameRulesController`, `SnippetController`, `GameFeatureController`, `GambleController`, `GameSpeedController`, `ReSpinController`
     - **Language Control**: `LanguageMenuController` (UTP-based language selection), `EgmLanguageController` (direct EGM language configuration)
     - **Configuration**: `EgmConfigurationController` (full EGM configuration orchestration including cold boot bypass, back office operations, and language setup)
   - **When to use**: When you need to coordinate multiple facades/services for a specific domain feature

### 3. **Provider Pattern**
   - **Location**: `Providers/` and `Providers/StatusDatabase/`
   - **Purpose**: Encapsulates data retrieval and state queries
   - **Responsibilities**:
     - Fetches data from the EGM or UTP modules
     - Caches or transforms data as needed
     - Provides read-only access to game state
     - Implements `IProvider` marker interface
     - Many inherit from `StatusDatabaseProviderBase` for consistent StatusDatabase queries
   - **Examples**: 
     - **General Providers**: `PaytableProvider`, `GameInfoProvider`
     - **StatusDatabase Providers**: `GameStatusProvider`, `GameFlowStatusProvider`, `BankStatusProvider`, `ConfigurationStatusProvider`, `FreeGameStatusProvider`, `GambleStatusProvider`, `GameRulesStatusProvider`, `WinCountingStatusProvider`
   - **Base Classes**: `StatusDatabaseProviderBase` provides common functionality for StatusDatabase queries
   - **When to use**: When you need to query or retrieve data without side effects

### 4. **Service Pattern**
   - **Location**: `Services/`
   - **Purpose**: Implements complex business logic and external integrations
   - **Responsibilities**:
     - File I/O operations
     - Image processing
     - Screenshot management
     - UTP command execution
     - Directory and filename generation
   - **Examples**: 
     - **Core Services**: `UtpCommandService`
     - **PGO Services**: `BaseGameScreenshotService`, `BonusGameScreenshotService`, `GameRulesScreenshotService`, `BannerAttachmentService`, `PGOScreenshotService`, `PGODirectoryService`, `PGOScreenshotFileNameService`
   - **When to use**: When implementing stateless business logic or external integrations

### 5. **Builder Pattern**
   - **Location**: `Builders/`
   - **Purpose**: Constructs complex objects step-by-step with fluent API
   - **Responsibilities**:
     - Provides fluent interface for object construction
     - Handles complex initialization logic
     - Ensures objects are created in valid states
   - **Examples**: `PGOTestOrchestratorBuilder`
   - **When to use**: When object creation requires multiple steps or configurations

### 6. **Orchestrator Pattern**
   - **Location**: `Orchestrators/`
   - **Purpose**: Manages complex, multi-step test workflows
   - **Responsibilities**:
     - Coordinates controllers, services, and providers
     - Implements end-to-end test scenarios
     - Manages workflow state and dependencies
     - Provides high-level test workflow APIs
   - **Examples**: `PGOTestOrchestrator`, `GameplayOrchestrator`
   - **When to use**: For complex test scenarios requiring multiple coordinated operations

### 7. **Validator Pattern**
   - **Location**: `Validators/`
   - **Purpose**: Encapsulates validation logic and assertions
   - **Responsibilities**:
     - Validates game state
     - Checks data integrity
     - Performs domain-specific assertions
   - **Examples**: `ReelsValidator`
   - **When to use**: When you need reusable validation logic across multiple tests

---

## Core Components

### Base Classes

#### `EgmTestBase`
- Base class for all test classes
- Provides access to:
  - `Egm`: EGM API for direct machine control
  - `Utp`: UTP client for module communication
  - `CancellationToken`: For async operation cancellation
- Handles test initialization and cleanup

#### `ModuleFacadeBase`
- Base class for all UTP module facades
- Provides common functionality:
  - Command execution via `IUtpCommandService`
  - Standardized command sending methods
  - Module name abstraction
- All facades inherit from this class

#### `StatusDatabaseProviderBase`
- Base class for providers that query the StatusDatabase
- Provides common functionality:
  - Typed value retrieval from StatusDatabase
  - Consistent error handling
  - Shared StatusDatabaseFacade dependency
- Implements `IProvider` marker interface

### Interfaces

#### `IModuleFacade`
- Marker interface for all UTP module facades
- Used for dependency injection registration
- Ensures consistent facade patterns across the codebase

#### `IProvider`
- Marker interface for all provider classes
- Used for dependency injection registration
- Identifies classes that retrieve and expose game state and configuration data

#### `IUtpCommandService`
- Contract for UTP command execution
- Methods:
  - `SendCommandAsync`: Fire-and-forget command execution
  - `SendCommandGetResponseAsync`: Command execution with response retrieval

### Key Utilities

#### `AutomationCommandExtensions`
- Extension methods for parsing UTP responses
- Methods:
  - `GetBooleanResult()`: Parses boolean results from UTP responses
  - `GetJsonNodeResult()`: Parses JSON responses
  - `GetImageArrayResult()`: Extracts base64-encoded images

#### `SnippetXmlParser`
- Utility for parsing snippet XML files
- Extracts snippet names and metadata from XML content

#### `EgmConfigurationUtilities`
- Helper methods for working with EGM configuration files
- Parses and validates `egm_configuration.yml`

#### `PGOImageProcessor`
- Image processing utilities for PGO screenshot operations
- Handles image manipulation and transformation

#### `AscentEgmExtensions`
- Extension methods for `AscentEgm` class from BugSweeper framework
- Methods:
  - `AddCreditsAndBypassStartingChooser()`: Adds credits and automatically handles chooser menu bypass when transitioning from 0 credits

---

## Configuration

### `appsettings.json`

Configure connection and application settings:

```json
{
  "ConnectionSettings": {
    "Address": "localhost",
    "UtpPort": 5780
  },
  "PGOSettings": {
    "EgmConfigurationFilePath": "Configuration/PGO/pgo_egm_configuration.yml",
    "EnabledLanguages": ["en-US", "es-ES"],
    "GameType": "Slots",
    "ScreenshotsDirectory": "C:\\Screenshots\\",
    "SnippetDirectory": "C:\\Snippets\\">
  }
}
```

**Settings**:
- `ConnectionSettings`: UTP connection configuration
  - `Address`: EGM IP address or hostname
  - `UtpPort`: UTP service port (default: 5780)
- `PGOSettings`: Paytable Generation Operation settings
  - `EgmConfigurationFilePath`: Path to PGO-specific EGM configuration file
  - `EnabledLanguages`: Array of language codes to test (e.g., ["en-US", "es-ES"])
  - `GameType`: Type of game being tested (e.g., "Slots", "Poker")
  - `ScreenshotsDirectory`: Output directory for captured screenshots
  - `SnippetDirectory`: Directory containing XML snippet files

### `egm_configuration.yml`

Define EGM configuration for game themes, variations, and denominations for testing:

```yaml
Themes:
  - Name: Theme1
    Games:
      - Name: AVV012345
        Denominations:
          - Denom: 1
            MinBet: 15
            MaxBet: 600
          - Denom: 5
            MinBet: 30
            MaxBet: 300
```

For detailed information on EGM configuration, see the [wiki](https://github.com/igt-all/bugsweeper-template/wiki/EGM-Configuration).

---

## Creating Tests

To create tests in **BugSweeper**, you can follow our examples on the [Creating Tests wiki page](https://github.com/igt-all/bugsweeper-template/wiki/Creating-Tests).

### Test Structure

All test classes should:
1. Inherit from `EgmTestBase`
2. Use `[TestFixture]` attribute
3. Use `[Test]` attribute for test methods
4. Follow the Arrange-Act-Assert pattern

### Example Test

```csharp
[TestFixture]
public class MyGameTests : EgmTestBase
{
    [Test]
    public async Task VerifyGamePlay()
    {
        // Arrange
        Egm.AddCredits(1000);
        
        // Act
        await PlayOneGame();
        
        // Assert
        Assert.That(Egm.GetWinAmount(), Is.GreaterThanOrEqualTo(0));
    }
}
```

### Using Facades

Facades provide clean interfaces to UTP modules:

```csharp
// Attract mode control
var attractFacade = new AttractFacade(utpCommandService);
await attractFacade.StartAttractAsync(CancellationToken);
var isActive = await attractFacade.IsAttractActiveAsync(CancellationToken);
await attractFacade.StopAttractAsync(CancellationToken);

// Button operations
var buttonsFacade = new ButtonsFacade(utpCommandService);
await buttonsFacade.PressButton("Spin", CancellationToken);
```

### Using Controllers

Controllers orchestrate complex operations:

```csharp
var snippetController = new SnippetController(saeFacade);
await snippetController.UploadActivateAndStartSnippetAsync(filePath, cancellationToken: CancellationToken);

// Language configuration example
var egmLanguageController = new EgmLanguageController(Egm);
await egmLanguageController.EnableLanguagesAsync(new[] { "en-US", "es-ES" });
await egmLanguageController.SetSingleLanguageAsync("en-US", LanguageCodes.AllLanguageCodes);
```

### Using Providers

Providers retrieve game state information:

```csharp
// Game status
var gameStatusProvider = new GameStatusProvider(statusDatabaseFacade);
var isGameActive = await gameStatusProvider.IsGameCycleActiveAsync();

// Game flow
var gameFlowProvider = new GameFlowStatusProvider(statusDatabaseFacade);
var isInBonus = await gameFlowProvider.IsInBonusGameAsync();
var isInBaseGame = await gameFlowProvider.IsInBaseGameAsync();

// Configuration
var configProvider = new ConfigurationStatusProvider(statusDatabaseFacade);
var enabledLanguages = await configProvider.GetEnabledLanguagesAsync();
var currentLanguage = await configProvider.GetCurrentLanguageAsync();

// Bank status
var bankProvider = new BankStatusProvider(statusDatabaseFacade);
var isCashoutEnabled = await bankProvider.IsCashoutEnabledAsync();

// Free game status
var freeGameProvider = new FreeGameStatusProvider(statusDatabaseFacade);
var spinCounter = await freeGameProvider.GetSpinCounterAsync();
var totalSpins = await freeGameProvider.GetNumSpinsAsync();

// Gamble status
var gambleProvider = new GambleStatusProvider(statusDatabaseFacade);
var isGambleActive = await gambleProvider.IsGambleActiveAsync();

// Win counting
var winCountingProvider = new WinCountingStatusProvider(statusDatabaseFacade);
var isRollupIdle = await winCountingProvider.IsWinRollupIdleAsync();
var canHandle = await winCountingProvider.CanHandleWinRollupAsync();

// Game rules
var gameRulesProvider = new GameRulesStatusProvider(statusDatabaseFacade);
var pageCount = await gameRulesProvider.GetGameRulePagesAsync();
var paylinePages = await gameRulesProvider.GetPaylinePageCountAsync();
```

### Using Orchestrators

Orchestrators manage complex workflows:

```csharp
var gameplayOrchestrator = new GameplayOrchestrator(
    gameCycleController,
    snippetController,
    featureController,
    gameStatusProvider);

await gameplayOrchestrator.SeedSnippetAndStartGameAsync(filePath, CancellationToken);
await gameplayOrchestrator.WaitForGameCompletionAsync(CancellationToken);
```

---

## Creating Custom UTP Tests

For more information, follow our wiki page on [how to create Custom UTP Tests](https://github.com/igt-all/bug-sweeper-template/wiki/Creating-Custom-UTP-Tests).

---

## Creating Test Routines

Refer to our Wiki page on [how to create Test Routines](https://github.com/igt-all/bug-sweeper-template/wiki/Creating-Test-Routines).

---

## Running Tests

### Option 1: Visual Studio Test Explorer

1. **Open Test Explorer**
    - Launch Visual Studio
    - Go to the Test menu at the top of Visual Studio
    - Click on Test Explorer. This will open the Test Explorer window, where you can see all the tests in your solution

2. **Run Tests**
    - In the Test Explorer, you will see a list of all the tests in your solution
    - To run all tests, click on the Run All button at the top of the Test Explorer
    - To run specific tests, select the tests you want to run and click on the Run Selected button

3. **Debug Tests**
    - If you need to debug a test, right-click on the test in the Test Explorer and select Debug. This will start the test in debug mode, allowing you to step through the code and inspect variables

4. **View Test Results**
    - After running the tests, the Test Explorer will display the results. You can see which tests passed, failed, or were skipped
    - Click on a test to see detailed information about the test run, including any error messages and stack traces for failed tests

5. **Re-run Failed Tests**
    - If some tests fail, you can quickly re-run just the failed tests. Click on the Run Failed Tests button in the Test Explorer

### Option 2: Command Line with NUnitLite

The project includes a console runner via `Program.cs`:

```bash
dotnet run -- [NUnitLite arguments]
```

Common arguments:
- `--where "cat==YourCategory"`: Run tests in a specific category
- `--workers=4`: Run tests in parallel
- `--result=TestResults.xml`: Output results to file

### Option 3: Publishing and Running as Executable

```bash
dotnet publish -c Release
cd bin\Release\net8.0\win-x64\publish
Tests.exe
```

---

## Contributing Guidelines

### Coding Standards

1. **Follow C# Naming Conventions**
   - PascalCase for public members, classes, and methods
   - camelCase for private fields (with `_` prefix for instance fields if preferred)
   - Descriptive names that convey intent

2. **XML Documentation**
   - All public classes, methods, and properties must have XML documentation
   - Use `<summary>`, `<param>`, `<returns>`, and `<exception>` tags
   - Provide clear, concise descriptions

3. **Async/Await Best Practices**
   - Use `async`/`await` for all I/O operations
   - Always accept `CancellationToken` for async methods
   - Suffix async methods with `Async`

4. **Error Handling**
   - Throw meaningful exceptions with descriptive messages
   - Use appropriate exception types
   - Document exceptions in XML comments

5. **Primary Constructors**
   - Use primary constructors (C# 12 feature) for classes with simple initialization
   - Promotes more concise and readable code
   - Examples: `StatusDatabaseProviderBase(StatusDatabaseFacade statusDatabaseFacade)`

### Adding New Components

#### Adding a New Facade

1. Create a new class in `Facades/` directory
2. Inherit from `ModuleFacadeBase`
3. Implement `IModuleFacade`
4. Override `ModuleName` property
5. Add XML documentation

```csharp
/// <summary>
/// Provides an abstraction for the MyModule UTP module.
/// </summary>
public class MyModuleFacade : ModuleFacadeBase
{
    protected override string ModuleName => "MyModule";
    
    public MyModuleFacade(IUtpCommandService utpService) 
        : base(utpService) { }
    
    public async Task<bool> DoSomethingAsync(CancellationToken ct = default)
    {
        var response = await SendCommandGetResponseAsync(
            "DoSomething", 
            cancellationToken: ct);
        return response.GetBooleanResult();
    }
}
```

#### Adding a New Controller

1. Create a new class in `Controllers/` directory (or `Controllers/Egm/` for direct EGM operations)
2. Inject required facades/services via constructor (use primary constructor if simple)
3. Implement high-level business logic
4. Add XML documentation

```csharp
/// <summary>
/// Controls feature X operations on the EGM.
/// </summary>
/// <param name="facade">The facade for module operations.</param>
/// <param name="provider">The data provider.</param>
public class FeatureXController(MyModuleFacade facade, DataProvider provider)
{
    public async Task ExecuteFeatureAsync(CancellationToken ct = default)
    {
        // Implementation using facade and provider
    }
}
```

#### Adding a New Provider

1. Create a new class in `Providers/` directory (or `Providers/StatusDatabase/` for StatusDatabase queries)
2. Implement `IProvider` marker interface
3. If querying StatusDatabase, inherit from `StatusDatabaseProviderBase`
4. Use primary constructor for dependency injection
5. Add XML documentation

```csharp
/// <summary>
/// Provides data about feature X from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying status properties.</param>
public class FeatureXProvider(StatusDatabaseFacade statusDatabaseFacade) 
    : StatusDatabaseProviderBase(statusDatabaseFacade)
{
    public async Task<int> GetFeatureValueAsync()
    {
        return await GetStatusValueAsync<int>("FeaturePath", "PropertyName");
    }
}
```

#### Adding a New Service

1. Create a new class in `Services/` directory
2. Define interface if needed (in `Interfaces/`)
3. Keep services stateless when possible
4. Use primary constructor for dependencies
5. Add XML documentation

```csharp
/// <summary>
/// Provides services for feature X operations.
/// </summary>
/// <param name="dependency">A required dependency.</param>
public class FeatureXService(IDependency dependency)
{
    public async Task ProcessAsync(string input)
    {
        // Stateless business logic
    }
}
```

#### Adding a New Orchestrator

1. Create a new class in `Orchestrators/` directory
2. Inject required controllers, services, and providers
3. Implement high-level workflow coordination
4. Use primary constructor for dependencies
5. Add XML documentation

```csharp
/// <summary>
/// Orchestrates complex workflow for feature X.
/// </summary>
/// <param name="controller">Controller for X operations.</param>
/// <param name="provider">Provider for X data.</param>
public class FeatureXOrchestrator(FeatureXController controller, FeatureXProvider provider)
{
    public async Task ExecuteWorkflowAsync(CancellationToken ct = default)
    {
        // Coordinate multiple operations
    }
}
```

### File Organization

- Group related files in subdirectories (e.g., `Services/PGO/`, `Constants/GGA/`, `Configurations/PGO/`, `Controllers/Egm/`, `Providers/StatusDatabase/`)
- Use feature-based organization for PGO-specific components
- Keep utilities in appropriate subdirectories (`Utilities/PGO/`, `Utilities/UtpCommonStudio/`)
- Place configuration files in `Configurations/` subdirectory when domain-specific
- Separate direct EGM operations in `Controllers/Egm/` from UTP-based controllers
- Place StatusDatabase query providers in `Providers/StatusDatabase/`

### Testing Best Practices

1. **Test Independence**: Each test should be independent and not rely on execution order
2. **Cleanup**: Use `[TearDown]` for cleanup operations
3. **Assertions**: Use NUnit's fluent assertion syntax
4. **Categories**: Tag tests with categories for selective execution
5. **Async Tests**: Always use `async Task` for asynchronous tests

### Pull Request Guidelines

1. Ensure all tests pass
2. Add XML documentation for new public APIs
3. Follow existing code patterns and conventions
4. Update this README if adding new architectural patterns
5. Include example usage for new facades/controllers/providers/orchestrators/services

---

## Additional Resources

- [Creating Tests Wiki](https://github.com/igt-all/bugsweeper-template/wiki/Creating-Tests)
- [Creating Custom UTP Tests Wiki](https://github.com/igt-all/bug-sweeper-template/wiki/Creating-Custom-UTP-Tests)
- [Creating Test Routines Wiki](https://github.com/igt-all/bug-sweeper-template/wiki/Creating-Test-Routines)
- [EGM Configuration Wiki](https://github.com/igt-all/bugsweeper-template/wiki/EGM-Configuration)
- [Getting Started Wiki](https://github.com/igt-all/bugsweeper-template/wiki/Getting-Started)

---

## Support

For questions, issues, or contributions, please refer to the project's GitHub repository and wiki documentation.
