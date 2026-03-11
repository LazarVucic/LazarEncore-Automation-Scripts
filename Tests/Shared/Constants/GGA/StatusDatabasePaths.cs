namespace Tests.Shared.Constants.GGA;

/// <summary>
/// Contains constant path strings for StatusDatabase queries.
/// Organized hierarchically to match the StatusDatabase structure.
/// </summary>
public static class StatusDatabasePaths
{
    public static class ConfigurationStatus
    {
        private const string Base = ".ConfigurationStatus";
        public const string MachineConfig = $"{Base}.MachineConfig";
        public const string DenomInformationsConfig = $"{Base}.DenomInformationsConfig";
        public const string DenomConfig = $"{Base}.DenomConfig";
        public const string CurrencyConfig = $"{Base}.CurrencyConfig";
        public const string AncillaryConfig = $"{Base}.AncillaryConfig";
        public const string VolumeConfig = $"{Base}.VolumeConfig";
        public const string ServiceButtonConfig = $"{Base}.ServiceButtonConfig";
        public const string LanguageConfig = $"{Base}.LanguageConfig";
        public const string GameConfig = $"{Base}.GameConfig";
        public const string CustomConfigItems = $"{Base}.CustomConfigItems";
        public const string GameSpecificPayVarPersistentConfig = $"{Base}.GameSpecificPayVarPersistentConfig";
        public const string GameSpecificThemePersistentConfig = $"{Base}.GameSpecificThemePersistentConfig";
        public const string GameSpecificVendorConfig = $"{Base}.GameSpecificVendorConfig";
        public const string IsTesterFriendly = $"{Base}.IsTesterFriendly";
        public const string AdjustedMonitorViewports = $"{Base}.AdjustedMonitorViewports";
        public const string ConfiguredMonitors = $"{Base}.ConfiguredMonitors";
        public const string DelayForSendingMessagesToPresentation = $"{Base}.DelayForSendingMessagesToPresentation";
        public const string DelayForSendingMessagesToLogic = $"{Base}.DelayForSendingMessagesToLogic";
        public const string DelayPerFrame = $"{Base}.DelayPerFrame";
    }

    public static class BankStatus
    {
        private const string Base = ".BankStatus";
        public const string BankMeter = $"{Base}.BankMeter";
        public const string PaidMeter = $"{Base}.PaidMeter";
        public const string PlayableMoney = $"{Base}.PlayableMoney";
        public const string TotalWin = $"{Base}.TotalWin";
        public const string LastMoneyWon = $"{Base}.LastMoneyWon";
        public const string LastMoneyWonReceivedSinceStart = $"{Base}.LastMoneyWonReceivedSinceStart";
        public const string IsPlayerWagerOfferable = $"{Base}.IsPlayerWagerOfferable";
        public const string IsCashOutOfferable = $"{Base}.IsCashOutOfferable";
    }

    public static class GameStatus
    {
        private const string Base = ".GameStatus";
        public const string GameMode = $"{Base}.GameMode";
        public const string GamePaused = $"{Base}.GamePaused";
        public const string GameLogicPaused = $"{Base}.GameLogicPaused";
        public const string DisplayState = $"{Base}.DisplayState";
        public const string LogicGameCycleActive = $"{Base}.LogicGameCycleActive";
        public const string ChangeDenomInProgress = $"{Base}.ChangeDenomInProgress";
        public const string ThemeSelectionRequested = $"{Base}.ThemeSelectionRequested";
        public const string GameCycleActive = $"{Base}.GameCycleActive";
        public const string GameCycleCanceled = $"{Base}.GameCycleCanceled";
        public const string NextStepActive = $"{Base}.NextStepActive";
        public const string InActivePlayMode = $"{Base}.InActivePlayMode";
        public const string InRegularActivePlayMode = $"{Base}.InRegularActivePlayMode";
        public const string IsGameSetupPresentationDone = $"{Base}.IsGameSetupPresentationDone";
        public const string PresentationSeed = $"{Base}.PresentationSeed";
        public const string IsExternalMenuActive = $"{Base}.IsExternalMenuActive";
        public const string ExternalInActivePlayMode = $"{Base}.ExternalInActivePlayMode";
    }

    public static class MptStatus
    {
        private const string Base = ".MptStatus";
        public const string SelectedStakeCombinationIndex = $"{Base}.SelectedStakeCombinationIndex";
        public const string AvailableStakeCombinationIndices = $"{Base}.AvailableStakeCombinationIndices";
        public const string OverallInstanceStakeCombinations = $"{Base}.OverallInstanceStakeCombinations";
        public const string CommonStakeItems = $"{Base}.CommonStakeItems";
        public const string TotalBetsForActiveInstanceCombinations = $"{Base}.TotalBetsForActiveInstanceCombinations";
        public const string ActiveInstanceBets = $"{Base}.ActiveInstanceBets";
        public const string ActiveInstanceStakeCombinations = $"{Base}.ActiveInstanceStakeCombinations";
        public const string TotalBet = $"{Base}.TotalBet";
        public const string MinBet = $"{Base}.MinBet";
        public const string StakeCombinationIndicesOfMinBet = $"{Base}.StakeCombinationIndicesOfMinBet";
        public const string MaxBet = $"{Base}.MaxBet";
        public const string StakeCombinationIndicesOfMaxBet = $"{Base}.StakeCombinationIndicesOfMaxBet";
        public const string ActivePaytableInstances = $"{Base}.ActivePaytableInstances";
        public const string PaytableDataInstances = $"{Base}.PaytableDataInstances";
        public const string DisplayableFeaturePotsInstances = $"{Base}.DisplayableFeaturePotsInstances";
        public const string FeaturePotSetupWinInfosInstances = $"{Base}.FeaturePotSetupWinInfosInstances";
        public const string WinPerInstance = $"{Base}.WinPerInstance";
        public const string WinInfos = $"{Base}.WinInfos";
        public const string DisplayableWinInfos = $"{Base}.DisplayableWinInfos";
        public const string RandomNumberPoolEnabled = $"{Base}.RandomNumberPoolEnabled";
        public const string WinCappingOccurred = $"{Base}.WinCappingOccurred";
        public const string IsGameFlowCanceled = $"{Base}.IsGameFlowCanceled";
        public const string IsExitCaseOfCurrentPaytableInstanceReached = $"{Base}.IsExitCaseOfCurrentPaytableInstanceReached";

        public static class NodesStatus
        {
            private const string Base = ".MptStatus.MptNodesStatus";
            public const string NodeAfterTransformation = $"{Base}.NodeAfterTransformation";
            public const string NodeAfterLoaded = $"{Base}.NodeAfterLoaded";
            public const string WaitForPresentationLoadingComplete = $"{Base}.WaitForPresentationLoadingComplete";
            public const string WaitForPresentationTransformationComplete = $"{Base}.WaitForPresentationTransformationComplete";
            public const string CurrentNode = $"{Base}.CurrentNode";
            public const string NextNode = $"{Base}.NextNode";

            /// <summary>
            /// Gets the path for a specific MPT node status property.
            /// </summary>
            /// <param name="instanceId">Instance ID (e.g., 1)</param>
            /// <param name="nodeId">Node ID (e.g., 0)</param>
            /// <param name="property">Property name (e.g., "TotalWin")</param>
            public static string GetNodeProperty(int instanceId, int nodeId, string property) =>
                $"{Base}.MptNodeStatus({instanceId}, {nodeId}).{property}";
        }

        public static class InstancesStatus
        {
            private const string Base = ".MptStatus.MptInstancesStatus";

            /// <summary>
            /// Gets the path for a specific MPT instance property.
            /// </summary>
            /// <param name="instanceIndex">Instance index (0-based)</param>
            /// <param name="property">Property name (e.g., "TotalWin")</param>
            public static string GetInstanceProperty(int instanceIndex, string property) =>
                $"{Base}.MptInstanceStatus{instanceIndex}.{property}";
        }
    }

    public static class ActivityStatus
    {
        private const string Base = ".ActivityStatus";
        public const string MachineActive = $"{Base}.MachineActive";
        public const string AttractModeEnabled = $"{Base}.AttractModeEnabled";
        public const string AttractModeInterval = $"{Base}.AttractModeInterval";
        public const string AttractModeInactivityDelay = $"{Base}.AttractModeInactivityDelay";
    }

    public static class CreditPlayoffStatus
    {
        private const string Base = ".CreditPlayoffStatus";
        public const string Status = $"{Base}.Status";
        public const string Bet = $"{Base}.Bet";
        public const string StopPosition = $"{Base}.StopPosition";
        public const string IsRevealingOutcome = $"{Base}.IsRevealingOutcome";
    }

    public static class WindowVisibilityStatus
    {
        private const string Base = ".WindowVisibilityStatus";
        public const string IsHideWindowPending = $"{Base}.IsHideWindowPending";
    }

    public static class GambleStatus
    {
        private const string Base = ".GambleStatus";
        public const string IsActive = $"{Base}.IsActive";
        public const string IsAncillaryGameOrTakeWinOffering = $"{Base}.IsAncillaryGameOrTakeWinOffering";
        public const string GambledAtLeastOnce = $"{Base}.GambledAtLeastOnce";
        public const string GambleAmount = $"{Base}.GambleAmount";
        public const string TakeWinAmount = $"{Base}.TakeWinAmount";
        public const string CurrentStep = $"{Base}.CurrentStep";
        public const string MaxSteps = $"{Base}.MaxSteps";
        public const string TotalBetUsedForAncillaryGameWager = $"{Base}.TotalBetUsedForAncillaryGameWager";
        public const string MaximumAllowedTakeWinAmount = $"{Base}.MaximumAllowedTakeWinAmount";
        public const string GambleWin = $"{Base}.GambleWin";
        public const string OutcomeCardNumber = $"{Base}.OutcomeCardNumber";
        public const string OutcomeCardSuit = $"{Base}.OutcomeCardSuit";
        public const string Outcome = $"{Base}.Outcome";
        public const string Initial10Cards = $"{Base}.Initial10Cards";
        public const string Last10Cards = $"{Base}.Last10Cards";
        public const string IsRevealingOutcome = $"{Base}.IsRevealingOutcome";
        public const string IsColorsPdAvailable = $"{Base}.IsColorsPdAvailable";
        public const string IsSuitsPdAvailable = $"{Base}.IsSuitsPdAvailable";
        public const string IsDecreasePdAvailable = $"{Base}.IsDecreasePdAvailable";
        public const string IsIncreasePdAvailable = $"{Base}.IsIncreasePdAvailable";
        public const string MaxStepsReached = $"{Base}.MaxStepsReached";
        public const string MaxAmountReached = $"{Base}.MaxAmountReached";
        public const string MaxAmountAlmostReached = $"{Base}.MaxAmountAlmostReached";
        public const string CardDecision = $"{Base}.CardDecision";
        public const string PlayerAction = $"{Base}.PlayerAction";
    }

    public static class VersionStatus
    {
        private const string Base = "._VersionStatus";
        public const string GameName = $"{Base}.GameName";
        public const string GameDisplayName = $"{Base}.GameDisplayName";
        public const string GameVersion = $"{Base}.GameVersion";
        public const string GGAVersion = $"{Base}.GGAVersion";
        public const string CsMptVersion = $"{Base}.CsMptVersion";
        public const string UnityVersion = $"{Base}.UnityVersion";
    }

    public static class SceneLoaderStatus
    {
        private const string Base = ".SceneLoaderStatus";
        public const string InitialScenesToLoad = $"{Base}.InitialScenesToLoad";
        public const string MandatoryScenesToLoad = $"{Base}.MandatoryScenesToLoad";
        public const string OptionalScenesToLoad = $"{Base}.OptionalScenesToLoad";
        public const string UnloadUnusedAssetsAfterSceneUnloading = $"{Base}.UnloadUnusedAssetsAfterSceneUnloading";
    }

    public static class ButtonEventDataQueueStatus
    {
        private const string Base = ".ButtonEventDataQueueStatus";
        public const string Peek = $"{Base}.Peek";
        public const string ButtonFunction = $"{Base}.ButtonFunction";
        public const string IsEmpty = $"{Base}.IsEmpty";
        public const string BecauseGameCycleActive = $"{Base}.BecauseGameCycleActive";
        public const string BecauseCreditPlayoffStatusActive = $"{Base}.BecauseCreditPlayoffStatusActive";
        public const string BecauseCreditPlayoffStatusChoosing = $"{Base}.BecauseCreditPlayoffStatusChoosing";
        public const string BecausePOSOpen = $"{Base}.BecausePOSOpen";
        public const string BecauseInterruptable = $"{Base}.BecauseInterruptable";
    }

    public static class GameFlowStatus
    {
        private const string Base = ".GameFlowStatus";
        public const string RunningFeatures = $"{Base}.RunningFeatures";
        public const string AutoPlayCanStart = $"{Base}.AutoPlayCanStart";
        public const string IsWaitingForOutcome = $"{Base}.IsWaitingForOutcome";
        public const string NextLogicDrivenPresentationNodes = $"{Base}.NextLogicDrivenPresentationNodes";
        public const string NextNonLogicDrivenPresentationNodes = $"{Base}.NextNonLogicDrivenPresentationNodes";
        public const string RunningPresentationNodes = $"{Base}.RunningPresentationNodes";
        public const string PresentationNodeHistory = $"{Base}.PresentationNodeHistory";
        public const string NextSuggestedPresentationNodes = $"{Base}.NextSuggestedPresentationNodes";
        public const string AllPresentationNodes = $"{Base}.AllPresentationNodes";
        public const string LogicDrivenPresentationNodes = $"{Base}.LogicDrivenPresentationNodes";
        public const string NonLogicDrivenPresentationNodes = $"{Base}.NonLogicDrivenPresentationNodes";
    }

    public static class StageStatus
    {
        private const string Base = ".StageStatus";
        public const string CurrentStage = $"{Base}.CurrentStage";
        public const string DesiredStage = $"{Base}.DesiredStage";
    }

    public static class BankSyncStatus
    {
        private const string Base = ".BankSyncStatus";
        public const string IsEnabled = $"{Base}.IsEnabled";
        public const string MachineIndex = $"{Base}.MachineIndex";
        public const string NumberOfMachines = $"{Base}.NumberOfMachines";
        public const string MachineSyncTimeLastMessageWasSent = $"{Base}.MachineSyncTimeLastMessageWasSent";
        public const string MachineSyncTimeLastMessageWasReceived = $"{Base}.MachineSyncTimeLastMessageWasReceived";
        public const string MachineIdsAndIndices = $"{Base}.MachineIdsAndIndices";
        public const string MachineId = $"{Base}.MachineId";
        public const string PrimaryId = $"{Base}.PrimaryId";
        public const string HeartBeatInterval = $"{Base}.HeartBeatInterval";
        public const string StaleMachineTimeout = $"{Base}.StaleMachineTimeout";
        public const string FrameBankSyncTime = $"{Base}.FrameBankSyncTime";
        public const string FrameMachineSyncTime = $"{Base}.FrameMachineSyncTime";
    }

    public static class AutoTypeTriggerAnalyzerStatus
    {
        private const string Base = ".AutoTypeTriggerAnalyzerStatus";
        public const string UniqueId = $"{Base}.UniqueId";
    }

    public static class WinPresentationStatus
    {
        private const string Base = ".WinPresentationStatus";
        public const string NeedsWinPresentation = $"{Base}.NeedsWinPresentation";
        public const string WinPresActive = $"{Base}.WinPresActive";
        public const string WinRanges = $"{Base}.WinRanges";
        public const string WinInterruptTimings = $"{Base}.WinInterruptTimings";
        public const string WinIntensity = $"{Base}.WinIntensity";
        public const string WinRangeType = $"{Base}.WinRangeType";
        public const string WinInfoMapping = $"{Base}.WinInfoMapping";
        public const string CurrentWinValue = $"{Base}.CurrentWinValue";
        public const string CurrentWinBetRatio = $"{Base}.CurrentWinBetRatio";
        public const string CurrentWinLevel = $"{Base}.CurrentWinLevel";
        public const string CustomWinValue = $"{Base}.CustomWinValue";
        public const string CustomWinBetRatio = $"{Base}.CustomWinBetRatio";
        public const string CustomWinLevel = $"{Base}.CustomWinLevel";
        public const string IsAutoPlayActive = $"{Base}.IsAutoPlayActive";

        /// <summary>
        /// Gets the path for a detailed win presentation status property.
        /// </summary>
        /// <param name="instance">Instance identifier (e.g., "0_3")</param>
        /// <param name="property">Property name (e.g., "DetailedWinPresActive")</param>
        public static string GetDetailedProperty(string instance, string property) =>
            $"{Base}.DetailedWinPresentationStatus_{instance}.{property}";
    }

    public static class WinCountingStatus
    {
        private const string Base = ".WinCountingStatus";
        public const string CurrentStartValue = $"{Base}.CurrentStartValue";
        public const string CurrentDifference = $"{Base}.CurrentDifference";
        public const string CurrentEndValue = $"{Base}.CurrentEndValue";
        public const string CurrentWinnerValue = $"{Base}.CurrentWinnerValue";
        public const string Status = $"{Base}.Status";
        public const string SendDoResetAfterCounting = $"{Base}.SendDoResetAfterCounting";
        public const string CustomStartValue = $"{Base}.CustomStartValue";
        public const string CustomEndValue = $"{Base}.CustomEndValue";
        public const string CurrentDuration = $"{Base}.CurrentDuration";
        public const string CurrentStartTime = $"{Base}.CurrentStartTime";
        public const string SyncBankToWinnerOnNextCounting = $"{Base}.SyncBankToWinnerOnNextCounting";
        public const string BankSyncedToWinner = $"{Base}.BankSyncedToWinner";
        public const string BankSyncToWinnerAllowed = $"{Base}.BankSyncToWinnerAllowed";
        public const string CurrentBankValue = $"{Base}.CurrentBankValue";
    }

    public static class VolumeStatus
    {
        private const string Base = ".VolumeStatus";
        public const string VolumeConfig = $"{Base}.VolumeConfig";
        public const string SoundGroupVolumeConfig = $"{Base}.SoundGroupVolumeConfig";
    }

    public static class MusicStatus
    {
        private const string Base = ".MusicStatus";

        /// <summary>
        /// Current music state as an integer enum.
        /// 0 = base game music. Value during bonus play must be confirmed on a live EGM.
        /// </summary>
        public const string MusicState = $"{Base}.MusicState";

        /// <summary>
        /// Whether music is currently enabled on the EGM.
        /// </summary>
        public const string MusicEnabled = $"{Base}.MusicEnabled";
    }

    public static class FrameLightStatus
    {
        private const string Base = ".FrameLightStatus";
        public const string AllowCoupling = $"{Base}.AllowCoupling";
        public const string FilterDuplicateHardwarePerStep = $"{Base}.FilterDuplicateHardwarePerStep";
        public const string ApplyCrystalCore27VS30EdgeLightsFix = $"{Base}.ApplyCrystalCore27VS30EdgeLightsFix";
        public const string CurrentPlayingFrameLightId = $"{Base}.CurrentPlayingFrameLightId";
        public const string FrameLightsMarkedForPlay = $"{Base}.FrameLightsMarkedForPlay";
        public const string AllFrameLights = $"{Base}.AllFrameLights";
    }

    public static class ProgressiveStatus
    {
        private const string Base = ".ProgressiveStatus";
        public const string LogicWaitsForReportHitsMessage = $"{Base}.LogicWaitsForReportHitsMessage";
        public const string LogicWaitsForPresentationDoneMessage = $"{Base}.LogicWaitsForPresentationDoneMessage";

        /// <summary>
        /// Gets the path for a specific progressive level property.
        /// </summary>
        /// <param name="level">Progressive level (0-16)</param>
        /// <param name="property">Property name (e.g., "CurrentProgressiveValue")</param>
        public static string GetLevelProperty(int level, string property) =>
            $"{Base}.LevelStatus{level}.{property}";
    }

    public static class AutoPlayStatus
    {
        private const string Base = ".AutoPlayStatus";
        public const string Active = $"{Base}.Active";
        public const string WaitingForLogicToConfirmStart = $"{Base}.WaitingForLogicToConfirmStart";
        public const string CanStopFinalWinPres = $"{Base}.CanStopFinalWinPres";
        public const string IsPlayerSelectableAutoplayAllowed = $"{Base}.IsPlayerSelectableAutoplayAllowed";
        public const string IsAutoPlayConfirmationRequired = $"{Base}.IsAutoPlayConfirmationRequired";
        public const string IsAutoPlayChangeGameSpeedAllowed = $"{Base}.IsAutoPlayChangeGameSpeedAllowed";
        public const string ModeChangedSender = $"{Base}.ModeChangedSender";
        public const string WaitForPlayerConfirmation = $"{Base}.WaitForPlayerConfirmation";
        public const string LogicAllowedStart = $"{Base}.LogicAllowedStart";
        public const string WaitingForLogicToConfirmStop = $"{Base}.WaitingForLogicToConfirmStop";
        public const string StartNoConfirmNeeded = $"{Base}.StartNoConfirmNeeded";
        public const string CanSkipPresentationsAndMakeDecisions = $"{Base}.CanSkipPresentationsAndMakeDecisions";
        public const string ShouldStopAutoplayInFeature = $"{Base}.ShouldStopAutoplayInFeature";
    }

    public static class AttractModeStatus
    {
        private const string Base = ".AttractModeStatus";
        public const string Allowed = $"{Base}.Allowed";
        public const string AttractModeActive = $"{Base}.AttractModeActive";
        public const string AttractModeCycleIndex = $"{Base}.AttractModeCycleIndex";
    }

    public static class PlayerSessionStatus
    {
        private const string Base = ".PlayerSessionStatus";
        public const string Active = $"{Base}.Active";
        public const string StartTime = $"{Base}.StartTime";
        public const string ParameterResetEnabled = $"{Base}.ParameterResetEnabled";
        public const string PendingResetParams = $"{Base}.PendingResetParams";
    }

    public static class GameRulesStatus
    {
        private const string Base = ".GameRulesStatus";
        public const string InitialPage = $"{Base}.InitialPage";
        public const string NumPages = $"{Base}.NumPages";
        public const string NumActivePages = $"{Base}.NumActivePages";
        public const string CurrentPage = $"{Base}.CurrentPage";
        public const string CurrentPageNumber = $"{Base}.CurrentPageNumber";
        public const string CurrentTab = $"{Base}.CurrentTab";
        public const string TotalPaylineSteps = $"{Base}.TotalPaylineSteps";
        public const string NumberOfPaylines = $"{Base}.NumberOfPaylines";
        public const string CurrentPaylineStep = $"{Base}.CurrentPaylineStep";
        public const string CurrentTabNumber = $"{Base}.CurrentTabNumber";
        public const string PageGroupStartIndices = $"{Base}.PageGroupStartIndices";
        public const string PageEnabledExpressions = $"{Base}.PageEnabledExpressions";
        public const string EnterAllowedByGameNode = $"{Base}.EnterAllowedByGameNode";
        public const string EnterPostponed = $"{Base}.EnterPostponed";
    }

    public static class GameRulesPaylinesStatus
    {
        private const string Base = ".GameRulesPaylinesStatus";
        public const string TotalPaylineSteps = $"{Base}.TotalPaylineSteps";
        public const string NumberOfPaylines = $"{Base}.NumberOfPaylines";
        public const string CurrentPaylineStep = $"{Base}.CurrentPaylineStep";
    }

    public static class SelfPlayStatus
    {
        private const string Base = ".SelfPlayStatus";
        public const string Active = $"{Base}.Active";
        public const string Interval = $"{Base}.Interval";
        public const string ButtonProbabilities = $"{Base}.ButtonProbabilities";
        public const string PhysicalButtonProbabilities = $"{Base}.PhysicalButtonProbabilities";
        public const string DefaultButtonProbability = $"{Base}.DefaultButtonProbability";
        public const string NotActiveButtonProbabilityFactor = $"{Base}.NotActiveButtonProbabilityFactor";
        public const string MoneyInMaxBetMultiplierFactor = $"{Base}.MoneyInMaxBetMultiplierFactor";
        public const string PlaySingleGame = $"{Base}.PlaySingleGame";
    }

    public static class VolumeSliderStatus
    {
        private const string Base = ".VolumeSliderStatus";
        public const string IsVolumeSliderOpen = $"{Base}.IsVolumeSliderOpen";
        public const string UseVolumeSlider = $"{Base}.UseVolumeSlider";
    }

    public static class GameSpeedStatus
    {
        private const string Base = ".GameSpeedStatus";
        public const string DefaultGameSpeed = $"{Base}.DefaultGameSpeed";
        public const string GameSpeed = $"{Base}.GameSpeed";
        public const string IsChangeGameSpeedAllowed = $"{Base}.IsChangeGameSpeedAllowed";
        public const string IsChangeSpeedDisabledByGameNode = $"{Base}.IsChangeSpeedDisabledByGameNode";
        public const string StagesWhereSpeedChangeIsDisabled = $"{Base}.StagesWhereSpeedChangeIsDisabled";
        public const string IsChangeSpeedDisabledByStage = $"{Base}.IsChangeSpeedDisabledByStage";
    }

    public static class DenomStatus
    {
        private const string Base = ".DenomStatus";
        public const string DenomIncentives = $"{Base}.DenomIncentives";
        public const string LastSessionTimeDenomChangedByPlayer = $"{Base}.LastSessionTimeDenomChangedByPlayer";
        public const string FirstVisibleScrollPosition = $"{Base}.FirstVisibleScrollPosition";
        public const string LastVisibleScrollPosition = $"{Base}.LastVisibleScrollPosition";
        public const string LastPossibleFirstScrollPosition = $"{Base}.LastPossibleFirstScrollPosition";
        public const string IsScrollingEnabled = $"{Base}.IsScrollingEnabled";
        public const string MaximumVisibleDenomsAtOnce = $"{Base}.MaximumVisibleDenomsAtOnce";
    }

    public static class MultiLanguageStatus
    {
        private const string Base = ".MultiLanguageStatus";
        public const string IsLanguageMenuOpen = $"{Base}.IsLanguageMenuOpen";
        public const string IsLanguageChangeAllowed = $"{Base}.IsLanguageChangeAllowed";
    }

    public static class StakesStatus
    {
        private const string Base = ".StakesStatus";
        public const string BetConfigurationLayoutInUse = $"{Base}.BetConfigurationLayoutInUse";
        public const string StakesAreStarter = $"{Base}.StakesAreStarter";
        public const string StakesCanBeStarterInUtilityMode = $"{Base}.StakesCanBeStarterInUtilityMode";
        public const string CloseAdvMultiplierOnDenomChange = $"{Base}.CloseAdvMultiplierOnDenomChange";

        /// <summary>
        /// Gets the path for a specific stake type property.
        /// </summary>
        /// <param name="stakeType">Stake type name (e.g., "Multiplier", "Lines", "AdvMultiplier")</param>
        /// <param name="property">Property name (e.g., "IsForced", "MappedStakeCombinationIndices")</param>
        public static string GetStakeTypeProperty(string stakeType, string property) =>
            $"{Base}.StakeTypesStatus.{stakeType}.{property}";
    }

    public static class PopUpStatus
    {
        private const string Base = ".PopUpStatus";
        public const string OpenPopUps = $"{Base}.OpenPopUps";
    }

    public static class ReelSlotsStatus
    {
        private const string Base = ".ReelSlotsStatus";
        public const string SpinningReelSlots = $"{Base}.SpinningReelSlots";
        public const string IsAnyReelslotSpinning = $"{Base}.IsAnyReelslotSpinning";
        public const string NumSpinningReelslots = $"{Base}.NumSpinningReelslots";
        public const string SpinningReelSlotIds = $"{Base}.SpinningReelSlotIds";
    }

    public static class OpaStatus
    {
        private const string Base = ".OpaStatus";
        public const string Active = $"{Base}.Active";
        public const string Fps = $"{Base}.Fps";
    }

    public static class GameAnalyticsStatus
    {
        private const string Base = ".GameAnalyticsStatus";
        public const string Available = $"{Base}.Available";
        public const string Enabled = $"{Base}.Enabled";
    }

    public static class TimeScaleStatus
    {
        private const string Base = ".TimeScaleStatus";
        public const string GameTimeScale = $"{Base}.GameTimeScale";
        public const string DebugTimeScale = $"{Base}.DebugTimeScale";
        public const string SpeedUpSimulationStep = $"{Base}.SpeedUpSimulationStep";
        public const string EffectiveTimeScale = $"{Base}.EffectiveTimeScale";
    }

    public static class GCSuperSchmaehStatus
    {
        private const string Base = ".GCSuperSchmaehStatus";
        public const string Enabled = $"{Base}.Enabled";
        public const string MaximumMBBeforeForcedGC = $"{Base}.MaximumMBBeforeForcedGC";
        public const string MaximumMBBeforeForcedGCWhileSmoothAnimation = $"{Base}.MaximumMBBeforeForcedGCWhileSmoothAnimation";
        public const string EnableDelayAfterGameCycleEnd = $"{Base}.EnableDelayAfterGameCycleEnd";
        public const string NumberOfSmoothAnimationRunning = $"{Base}.NumberOfSmoothAnimationRunning";
    }

    public static class SimulatorStatus
    {
        private const string Base = ".SimulatorStatus";
        public const string WindowOpen = $"{Base}.WindowOpen";
        public const string AbsSimulatorEnabled = $"{Base}.AbsSimulatorEnabled";
        public const string SaeSimulatorEnabled = $"{Base}.SaeSimulatorEnabled";
        public const string AutoContinueOnPlayerInputDuringSae = $"{Base}.AutoContinueOnPlayerInputDuringSae";
        public const string AutoClearLastSnippets = $"{Base}.AutoClearLastSnippets";
        public const string ShouldAbort = $"{Base}.ShouldAbort";
        public const string CreditsToAdd = $"{Base}.CreditsToAdd";
        public const string SelectedEntriesType = $"{Base}.SelectedEntriesType";
        public const string SelectedCategories = $"{Base}.SelectedCategories";
        public const string Entries = $"{Base}.Entries";
        public const string AllEntries = $"{Base}.AllEntries";
        public const string Categories = $"{Base}.Categories";
        public const string VisibleEntries = $"{Base}.VisibleEntries";
        public const string MaxNumEntriesPerInstance = $"{Base}.MaxNumEntriesPerInstance";
        public const string MaxLastGameRecordings = $"{Base}.MaxLastGameRecordings";
    }

    public static class ResponsibleGamingStatus
    {
        private const string Base = ".ResponsibleGamingStatus";
        public const string Enabled = $"{Base}.Enabled";
    }

    public static class MaxDenomProgressiveStatus
    {
        private const string Base = ".MaxDenomProgressiveStatus";
        public const string Denomination = $"{Base}.Denomination";

        /// <summary>
        /// Gets the path for a specific max denom progressive level property.
        /// </summary>
        /// <param name="level">Progressive level (0-16)</param>
        /// <param name="property">Property name (e.g., "CurrentProgressiveValue")</param>
        public static string GetLevelProperty(int level, string property) =>
            $"{Base}.LevelStatus{level}.{property}";
    }

    public static class MaxDenomMptStatus
    {
        private const string Base = ".MaxDenomMptStatus";
        public const string OtherDenom = $"{Base}.OtherDenom";
        public const string PaytableDataInstances = $"{Base}.PaytableDataInstances";
        public const string MinBet = $"{Base}.MinBet";
        public const string StakeCombinationIndicesOfMinBet = $"{Base}.StakeCombinationIndicesOfMinBet";
        public const string StakeCombinationsOfMinBet = $"{Base}.StakeCombinationsOfMinBet";
        public const string MaxBet = $"{Base}.MaxBet";
        public const string StakeCombinationIndicesOfMaxBet = $"{Base}.StakeCombinationIndicesOfMaxBet";
        public const string StakeCombinationsOfMaxBet = $"{Base}.StakeCombinationsOfMaxBet";
    }

    public static class GameOverridesStatus
    {
        private const string Base = ".GameOverridesStatus";
        public const string IsChangeGameSpeedAllowed = $"{Base}.IsChangeGameSpeedAllowed";
    }

    public static class FreeGameStatus
    {
        private const string Base = ".FreeGameStatus";
        public const string SpinCounter = $"{Base}.SpinCounter";
        public const string NumSpins = $"{Base}.NumSpins";
        public const string AdditionalSpins = $"{Base}.AdditionalSpins";
        public const string IsStartDisplayVisible = $"{Base}.IsStartDisplayVisible";
        public const string IsStartButtonEnabled = $"{Base}.IsStartButtonEnabled";
        public const string IsBonusTriggered = $"{Base}.IsBonusTriggered";
    }

    public static class ProgressiveHitStatus
    {
        private const string Base = ".ProgressiveHitStatus";
        public const string ProgressiveHit = $"{Base}.ProgressiveHit";
        public const string JackpotHit = $"{Base}.JackpotHit";
        public const string ProgressiveHitPending = $"{Base}.ProgressiveHitPending";
    }

    public static class JackpotStatus
    {
        private const string Base = ".JackpotStatus";
        public const string P4Jackpot = $"{Base}.P4Jackpot";
        public const string MaxP4Jackpot = $"{Base}.MaxP4Jackpot";
    }

    public static class MultiplierStatus
    {
        private const string Base = ".MultiplierStatus";
        public const string IsMultiplierPresent = $"{Base}.IsMultiplierPresent";
    }

    public static class BaseGameRulesStatus
    {
        private const string Base = ".BaseGameRulesStatus";
        public const string SymbolPaysValues = $"{Base}.SymbolPaysValues";
        public const string ScatterPaysValue = $"{Base}.ScatterPaysValue";
        public const string ExitCase = $"{Base}.ExitCase";
        public const string ExitDisplay = $"{Base}.ExitDisplay";
        public const string ExitCases = $"{Base}.ExitCases";
        public const string ExitDisplays = $"{Base}.ExitDisplays";
    }

    public static class PersistencePotVisualDataStatus
    {
        private const string Base = ".PersistencePotVisualDataStatus";
        public const string LevelData = $"{Base}.LevelData";
        public const string LevelTeaseData = $"{Base}.LevelTeaseData";
    }

    public static class PersistencePotStatus
    {
        private const string Base = ".PersistencePotStatus";
        public const string Pots = $"{Base}.Pots";
        public const string PotsActionData = $"{Base}.PotsActionData";
        public const string WaitingForPotPresentation = $"{Base}.WaitingForPotPresentation";
    }

    public static class SessionStatisticsStatus
    {
        private const string Base = ".SessionStatisticsStatus";
        public const string GamesPlayed = $"{Base}.GamesPlayed";
        public const string CreditsBet = $"{Base}.CreditsBet";
        public const string CreditsWon = $"{Base}.CreditsWon";
        public const string PaybackPercentage = $"{Base}.PaybackPercentage";
        public const string AverageWin = $"{Base}.AverageWin";
        public const string HighestWin = $"{Base}.HighestWin";
        public const string GamesAwardingCredits = $"{Base}.GamesAwardingCredits";
        public const string HitFrequency = $"{Base}.HitFrequency";
        public const string GamesSinceLastFeature = $"{Base}.GamesSinceLastFeature";
    }

    public static class PrecogStatus
    {
        private const string Base = ".PrecogStatus";
        public const string BaseWin = $"{Base}.BaseWin";
        public const string PrecogActive = $"{Base}.PrecogActive";
        public const string AlwaysCheck = $"{Base}.AlwaysCheck";
        public const string Process = $"{Base}.Process";
    }

    public static class BingoPortalStatus
    {
        private const string Base = ".BingoPortalStatus";
        public const string GameBetData = $"{Base}.GameBetData";
        public const string RulesBetData = $"{Base}.RulesBetData";
        public const string AllRulesBetData = $"{Base}.AllRulesBetData";
        public const string DaubNowMessage = $"{Base}.DaubNowMessage";
        public const string ConfigurationOptions = $"{Base}.ConfigurationOptions";
        public const string PatternResponse = $"{Base}.PatternResponse";
        public const string ShouldUpdateBingoPortalContent = $"{Base}.ShouldUpdateBingoPortalContent";
        public const string ShouldStartWincycle = $"{Base}.ShouldStartWincycle";
        public const string CardSpots = $"{Base}.CardSpots";
        public const string Balls = $"{Base}.Balls";
        public const string BallValues = $"{Base}.BallValues";
        public const string Prizes = $"{Base}.Prizes";
        public const string DisplayableWinList = $"{Base}.DisplayableWinList";
        public const string WinCycleDisplayPattern = $"{Base}.WinCycleDisplayPattern";
        public const string CardId = $"{Base}.CardId";
        public const string DrawId = $"{Base}.DrawId";
        public const string DisplayMode = $"{Base}.DisplayMode";
        public const string BingoGrandPrizeEnabled = $"{Base}.BingoGrandPrizeEnabled";
        public const string BallCount = $"{Base}.BallCount";
        public const string WinCycleInterval = $"{Base}.WinCycleInterval";
        public const string CardScale = $"{Base}.CardScale";
        public const string PatternNavigationEnabled = $"{Base}.PatternNavigationEnabled";
        public const string LastEnrolledGameWinningPattern = $"{Base}.LastEnrolledGameWinningPattern";
        public const string PatternsRequested = $"{Base}.PatternsRequested";
        public const string BingoGameProgressivePrizeIds = $"{Base}.BingoGameProgressivePrizeIds";
    }

    public static class BingoViewportStatus
    {
        private const string Base = ".BingoViewportStatus";
        public const string Monitors = $"{Base}.Monitors";
    }

    public static class BingoColorsStatus
    {
        private const string Base = ".BingoColors";
        public const string FontColor = $"{Base}.FontColor";
        public const string DefaultColor = $"{Base}.DefaultColor";
        public const string MarkedColor = $"{Base}.MarkedColor";
        public const string SeePaysMarkedColor = $"{Base}.SeePaysMarkedColor";
        public const string UnderInterimBallCountThresholdColor = $"{Base}.UnderInterimBallCountThresholdColor";
        public const string OverInterimBallCountThresholdColor = $"{Base}.OverInterimBallCountThresholdColor";
        public const string WinInterimColor = $"{Base}.WinInterimColor";
        public const string WinProgressiveColor = $"{Base}.WinProgressiveColor";
        public const string WinBingoColor = $"{Base}.WinBingoColor";
        public const string LowVisibilityBackgroundTransparency = $"{Base}.LowVisibilityBackgroundTransparency";
        public const string LowVisibilityFontTransparency = $"{Base}.LowVisibilityFontTransparency";
        public const string DefaultColorHex = $"{Base}.DefaultColorHex";
        public const string MarkedColorHex = $"{Base}.MarkedColorHex";
        public const string SeePaysMarkedColorHex = $"{Base}.SeePaysMarkedColorHex";
        public const string UnderInterimBallCountThresholdColorHex = $"{Base}.UnderInterimBallCountThresholdColorHex";
        public const string OverInterimBallCountThresholdColorHex = $"{Base}.OverInterimBallCountThresholdColorHex";
        public const string WinInterimColorHex = $"{Base}.WinInterimColorHex";
        public const string WinProgressiveColorHex = $"{Base}.WinProgressiveColorHex";
        public const string WinBingoColorHex = $"{Base}.WinBingoColorHex";
    }

    public static class ExtraWinStatus
    {
        private const string Base = ".ExtraWinStatus";
        public const string CurrentGamePaysEndValue = $"{Base}.CurrentGamePaysEndValue";
        public const string ExtraWin = $"{Base}.ExtraWin";
        public const string ExtraWinInGamePays = $"{Base}.ExtraWinInGamePays";
    }
}