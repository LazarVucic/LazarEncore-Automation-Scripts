namespace Tests.Shared.Controllers.Configuration.Egm;

using BugSweeper.EgmConfiguration;
using BugSweeper.Tests;
using global::Tests.Shared.Extensions;

/// <summary>
/// Controller for managing EGM configuration operations.
/// Provides high-level orchestration for direct EGM configuration changes.
/// </summary>
/// <param name="egmTestBase">The base test class for EGM tests.</param>
/// <param name="languageController">The controller for managing EGM languages.</param>
public class EgmConfigurationController(
    EgmTestBase egmTestBase, 
    EgmLanguageController languageController)
{
    #region Public Methods

    /// <summary>
    /// Configures the EGM by bypassing cold boot, entering back office, applying configuration, and exiting.
    /// </summary>
    /// <param name="config">The EGM configuration to apply.</param>
    /// <param name="enabledLanguages">The list of languages to enable on the EGM.</param>
    /// <param name="disabledLanguages">
    ///     The list of languages to disable on the EGM. The list filters out languages that exist in the
    ///     <see paramref="enabledLanguages"/> parameter.
    /// </param>
    /// <param name="creditAmount">Optional amount of credits to add to the EGM after configuration completes.</param>
    public async Task ConfigureEgmAsync(
        EgmConfiguration config, 
        List<string>? enabledLanguages = null, 
        List<string>? disabledLanguages = null,
        int? creditAmount = null)
    {
        // Step 1: Bypass Cold Boot, if applicable

        if(egmTestBase.Egm.Configure.ColdBoot.BypassColdBootConfig())
        {
            await Task.Delay(10000); // Wait for EGM to stabilize
        }

        // Step 2: Enter Back Office, apply game configuration, and exit to active game

        egmTestBase.Egm.GetSystemMenu().EnterBackOffice();
        await Task.Delay(5000); // Wait for back office to load

        egmTestBase.ConfigureEgm(config);
        await Task.Delay(2000); // Wait for configuration to apply

        // ExitBackOffice() has a tendency to fail even though it does successfully exit,
        // wrap in try-catch to suppress issue.
        try
        {
            egmTestBase.Egm.GetSystemMenu().ExitBackOffice();
        }
        catch
        {
            // Intentionally suppress exception - ExitBackOffice may throw but still succeeds
        }
        await Task.Delay(15000); // Wait for EGM to resume

        // Step 3: Re-enter Back Office to configure enabled languages, if applicable
        // Note: Language changes via EgmClientsLite require execution with an active
        // game to take effect

        if (enabledLanguages != null || disabledLanguages != null)
        {
            enabledLanguages ??= [];
            disabledLanguages ??= [];
            await ConfigureEnabledLanguagesAsync(
                enabledLanguages, 
                disabledLanguages);

            egmTestBase.Egm.GetSystemMenu().EnterBackOffice();
            await Task.Delay(5000); // Wait for back office to load

            // ExitBackOffice() has a tendency to fail even though it does successfully exit,
            // wrap in try-catch to suppress issue.
            try
            {
                egmTestBase.Egm.GetSystemMenu().ExitBackOffice();
            }
            catch
            {
                // Intentionally suppress exception - ExitBackOffice may throw but still succeeds
            }
            await Task.Delay(10000); // Wait for EGM to resume
        }

        // Step 4: Add credits to EGM for gameplay, if specified

        if (creditAmount.HasValue)
        {
            egmTestBase.Egm.AddCreditsAndBypassStartingChooser(creditAmount.Value);
            await Task.Delay(10000); // Wait for credits to register
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Configures the enabled languages on the EGM.
    /// </summary>
    /// <param name="enabledLanguages">The list of languages to enable.</param>
    /// <param name="disabledLanguages">The list of languages to disable.</param>
    private async Task ConfigureEnabledLanguagesAsync(
        List<string> enabledLanguages, 
        List<string> disabledLanguages)
    {
        // Disable all languages that are not in the enabled list
        var languagesToDisable = disabledLanguages
            .Where(lang => !enabledLanguages.Contains(lang, StringComparer.OrdinalIgnoreCase));

        await languageController.DisableLanguagesAsync(languagesToDisable);
        await languageController.EnableLanguagesAsync(enabledLanguages);
    }

    #endregion
}
