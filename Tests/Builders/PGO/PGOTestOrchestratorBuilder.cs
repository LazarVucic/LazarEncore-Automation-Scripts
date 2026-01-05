namespace Tests.Builders.PGO;

using Configuration.PGO;
using Controllers;
using Facades;
using Providers.StatusDatabase;
using Interfaces;
using Orchestrators;
using Orchestrators.PGO;
using Providers;
using Services.PGO;
using Validators;

#region Builder

/// <summary>
/// Builder for constructing a PGOTestOrchestrator with all required dependencies.
/// Handles async initialization of configuration-dependent values.
/// </summary>
/// <param name="utpService">UTP command service for communication with the EGM.</param>
/// <param name="pgoSettings">Application configuration for settings and paths.</param>
public class PGOTestOrchestratorBuilder(
    IUtpCommandService utpService,
    PGOSettings pgoSettings)
{
    #region Public Methods

    /// <summary>
    /// Asynchronously builds and configures a PGOTestOrchestrator instance with all required dependencies.
    /// </summary>
    /// <returns>A fully configured PGOTestOrchestrator instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown when game info retrieval fails or ProjectDescription is not found.</exception>
    public async Task<PGOTestOrchestrator> BuildAsync()
    {
        var facades = CreateFacades();
        var providers = CreateProviders(facades);
        var controllers = CreateControllers(facades, providers);
        var validators = CreateValidators(facades);
        var orchestrators = CreateOrchestrators(controllers, providers);

        var themeName = await providers.GameInfoProvider.GetProjectDescriptionAsync();
        var gameType = pgoSettings.GameType;
        var screenshotsDirectory = pgoSettings.ScreenshotsDirectory;
        var imageName = $"{gameType}_{themeName}";

        var services = CreateServices(
            facades,
            providers,
            controllers,
            orchestrators,
            validators,
            screenshotsDirectory);

        return new PGOTestOrchestrator(
            imageName,
            themeName,
            controllers.LanguageMenuController,
            controllers.DenomController,
            providers.ConfigurationStatusProvider,
            providers.PaytableProvider,
            services.GameRulesService,
            services.BaseGameService,
            services.BonusGameService
        );
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Creates and initializes all facade dependencies required for PGO operations.
    /// </summary>
    /// <returns>A PGOFacades instance containing all configured facades.</returns>
    private PGOFacades CreateFacades()
    {
        return new PGOFacades
        {
            SaeFacade = new SaeFacade(utpService),
            StatusDatabaseFacade = new StatusDatabaseFacade(utpService),
            ButtonsFacade = new ButtonsFacade(utpService),
            GameSpeedFacade = new GameSpeedFacade(utpService),
            GameRulesFacade = new GameRulesFacade(utpService),
            ScreenshotFacade = new ScreenshotFacade(utpService),
            GgaInfoFacade = new GGAInfoFacade(utpService)
        };
    }

    /// <summary>
    /// Creates and initializes all provider dependencies required for PGO operations.
    /// </summary>
    /// <returns>A PGOProviders instance containing all configured providers.</returns>
    private static PGOProviders CreateProviders(PGOFacades facades)
    {
        return new PGOProviders
        {
            ConfigurationStatusProvider = new ConfigurationStatusProvider(facades.StatusDatabaseFacade),
            FreeGameStatusProvider = new FreeGameStatusProvider(facades.StatusDatabaseFacade),
            GambleStatusProvider = new GambleStatusProvider(facades.StatusDatabaseFacade),
            GameInfoProvider = new GameInfoProvider(facades.GgaInfoFacade),
            GameRulesStatusProvider = new GameRulesStatusProvider(facades.StatusDatabaseFacade),
            GameFlowStatusProvider = new GameFlowStatusProvider(facades.StatusDatabaseFacade),
            GameStatusProvider = new GameStatusProvider(facades.StatusDatabaseFacade),
            PaytableProvider = new PaytableProvider(facades.SaeFacade),
            WinCountingStatusProvider = new WinCountingStatusProvider(facades.StatusDatabaseFacade)
        };
    }

    /// <summary>
    /// Creates and configures all orchestrator dependencies required for PGO operations.
    /// </summary>
    /// <param name="controllers">The controllers to be injected into orchestrators.</param>
    /// <param name="providers">The providers to be injected into orchestrators.</param>
    /// <returns>A PGOOrchestrators instance containing all configured orchestrators.</returns>
    private static PGOOrchestrators CreateOrchestrators(
        PGOControllers controllers,
        PGOProviders providers)
    {
        return new PGOOrchestrators
        {
            GameplayOrchestrator = new GameplayOrchestrator(
                controllers.GameCycleController,
                controllers.SnippetController,
                controllers.GameFeatureController,
                controllers.CashInController,
                providers.GameStatusProvider
            )
        };
    }

    /// <summary>
    /// Creates and configures all controller dependencies with their required facade dependencies.
    /// </summary>
    /// <param name="facades">The facades to be injected into controllers.</param>
    /// <param name="providers">The providers to be injected into controllers.</param>
    /// <returns>A PGOControllers instance containing all configured controllers.</returns>
    private static PGOControllers CreateControllers(
        PGOFacades facades,
        PGOProviders providers)
    {
        var gambleController = new GambleController(
            facades.ButtonsFacade,
            providers.GambleStatusProvider,
            providers.WinCountingStatusProvider
        );
        var respinController = new ReSpinController(
            facades.ButtonsFacade,
            providers.GameFlowStatusProvider
        );

        return new PGOControllers
        {
            CashInController = new CashInController(
                facades.ButtonsFacade),
            GameCycleController = new GameCycleController(
                providers.GameFlowStatusProvider, 
                facades.ButtonsFacade),
            GameFeatureController = new GameFeatureController(
                gambleController,
                respinController),
            GameSpeedController = new GameSpeedController(
                facades.GameSpeedFacade),
            LanguageMenuController = new LanguageMenuController(
                facades.ButtonsFacade
            ),
            GameRulesController = new GameRulesController(
                facades.GameRulesFacade, 
                facades.ButtonsFacade
            ),
            DenomController = new DenomController(
                providers.PaytableProvider,
                providers.ConfigurationStatusProvider,
                facades.ButtonsFacade
            ),
            SnippetController = new SnippetController(
                facades.SaeFacade)
        };
    }

    private static PGOValidators CreateValidators(
        PGOFacades facades)
    {
        return new PGOValidators
        {
            ReelsValidator = new ReelsValidator(
                facades.StatusDatabaseFacade)
        };
    }

    /// <summary>
    /// Creates and configures all service dependencies for screenshot capture and management.
    /// </summary>
    /// <param name="facades">The facades to be injected into services.</param>
    /// <param name="providers">The providers to be injected into services.</param>
    /// <param name="controllers">The controllers to be injected into services.</param>
    /// <param name="orchestrators">The orchestrators to be injected into services.</param>
    /// <param name="screenshotsDirectory">The directory path for storing captured screenshots.</param>
    /// <returns>A PGOServices instance containing all configured services.</returns>
    private static PGOServices CreateServices(
        PGOFacades facades,
        PGOProviders providers,
        PGOControllers controllers,
        PGOOrchestrators orchestrators,
        PGOValidators validators,
        string screenshotsDirectory)
    {
        var bannerService = new BannerAttachmentService();
        var screenshotManager = new PGOScreenshotService(
            facades.SaeFacade,
            facades.ScreenshotFacade,
            bannerService);

        var directoryService = new PGODirectoryService(screenshotsDirectory);
        var fileNameService = new PGOScreenshotFileNameService();

        return new PGOServices
        {
            GameRulesService = new GameRulesScreenshotService(
                controllers.GameRulesController,
                providers.GameRulesStatusProvider,
                screenshotManager,
                directoryService,
                fileNameService
            ),
            BaseGameService = new BaseGameScreenshotService(
                orchestrators.GameplayOrchestrator,
                controllers.GameSpeedController,
                screenshotManager,
                directoryService,
                fileNameService
            ),
            BonusGameService = new BonusGameScreenshotService(
                orchestrators.GameplayOrchestrator,
                controllers.GameSpeedController,
                providers.FreeGameStatusProvider,
                validators.ReelsValidator,
                screenshotManager,
                directoryService,
                fileNameService
            )
        };
    }

    #endregion

    #region Dependency Holders

    /// <summary>
    /// Container class that holds references to all facade dependencies required for PGO orchestration.
    /// Facades provide abstraction over direct UTP command execution.
    /// </summary>
    private record PGOFacades
    {
        public required SaeFacade SaeFacade { get; init; }
        public required StatusDatabaseFacade StatusDatabaseFacade { get; init; }
        public required ButtonsFacade ButtonsFacade { get; init; }
        public required GameSpeedFacade GameSpeedFacade { get; init; }
        public required GameRulesFacade GameRulesFacade { get; init; }
        public required ScreenshotFacade ScreenshotFacade { get; init; }
        public required GGAInfoFacade GgaInfoFacade { get; init; }
    }

    /// <summary>
    /// Container class that holds references to all provider dependencies required for PGO orchestration.
    /// Providers are responsible for querying and delivering data from the EGM.
    /// </summary>
    private record PGOProviders
    {
        public required ConfigurationStatusProvider ConfigurationStatusProvider { get; init; }
        public required FreeGameStatusProvider FreeGameStatusProvider { get; init; }
        public required GambleStatusProvider GambleStatusProvider { get; init; }
        public required GameInfoProvider GameInfoProvider { get; init; }
        public required GameRulesStatusProvider GameRulesStatusProvider { get; init; }
        public required GameFlowStatusProvider GameFlowStatusProvider { get; init; }
        public required GameStatusProvider GameStatusProvider { get; init; }
        public required PaytableProvider PaytableProvider { get; init; }
        public required WinCountingStatusProvider WinCountingStatusProvider { get; init; }
    }

    /// <summary>
    /// Container class that holds references to all orchestrator dependencies required for PGO orchestration.
    /// Orchestrators coordinate high-level workflows by combining multiple controllers and providers.
    /// </summary>
    private record PGOOrchestrators
    {
        public required GameplayOrchestrator GameplayOrchestrator { get; init; }
    }

    /// <summary>
    /// Container class that holds references to all controller dependencies required for PGO orchestration.
    /// Controllers manage game state and coordinate interactions between facades.
    /// </summary>
    private record PGOControllers
    {
        public required CashInController CashInController { get; init; }
        public required GameCycleController GameCycleController { get; init; }
        public required GameFeatureController GameFeatureController { get; init; }
        public required GameSpeedController GameSpeedController { get; init; }
        public required LanguageMenuController LanguageMenuController { get; init; }
        public required GameRulesController GameRulesController { get; init; }
        public required DenomController DenomController { get; init; }
        public required SnippetController SnippetController { get; init; }
    }

    /// <summary>
    /// Container class that holds references to all validator dependencies required for PGO orchestration.
    /// Validators provide reusable validation logic for verifying game state and reel configurations.
    /// </summary>
    private record PGOValidators
    {
        public required ReelsValidator ReelsValidator { get; init; }
    }

    /// <summary>
    /// Container class that holds references to all service dependencies required for PGO orchestration.
    /// Services provide high-level functionality for screenshot capture and game testing workflows.
    /// </summary>
    private record PGOServices
    {
        public required GameRulesScreenshotService GameRulesService { get; init; }
        public required BaseGameScreenshotService BaseGameService { get; init; }
        public required BonusGameScreenshotService BonusGameService { get; init; }
    }

    #endregion
}

#endregion
