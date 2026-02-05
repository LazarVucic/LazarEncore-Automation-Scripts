namespace Tests.Features.ThemeRegCheck.Models;

/// <summary>
/// Contains all localization data for themes required for validation.
/// Includes language folder/file mappings, theme IDs, and sbX descriptions for each theme.
/// </summary>
public class ThemeLocalizationValidationContext
{
    /// <summary>
    /// Gets the list of theme localization data for each theme, including language folder/file mapping, theme ID, and sbX description.
    /// </summary>
    public required List<ThemeLocalizationData> LocalizationDataList { get; init; }

    
}
