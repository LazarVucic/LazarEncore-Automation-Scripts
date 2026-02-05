namespace Tests.Shared.Constants;

using System.Collections.Generic;

/// <summary>
/// Provides constants for language and culture codes used in testing.
/// </summary>
public static class LanguageCodes
{
    /// <summary>
    /// Gets a list of all supported language codes.
    /// </summary>
    public static readonly List<string> AllCodes =
    [
        Bulgarian,
        Czech,
        EnglishAustralia,
        English,
        Spanish,
        FrenchCanadian,
        French,
        Icelandic,
        PortugueseBrazil,
        Portuguese,
        Romanian,
        SerbianLatin,
        Ukrainian,
        Chinese
    ];

    /// <summary>
    /// Bulgarian language code (Bulgaria).
    /// </summary>
    public const string Bulgarian = "bg-BG";

    /// <summary>
    /// Czech language code (Czech Republic).
    /// </summary>
    public const string Czech = "cs-CZ";

    /// <summary>
    /// English language code (Australia).
    /// </summary>
    public const string EnglishAustralia = "en-AU";

    /// <summary>
    /// English language code (United States).
    /// </summary>
    public const string English = "en-US";

    /// <summary>
    /// Spanish language code (Spain).
    /// </summary>
    public const string Spanish = "es-ES";

    /// <summary>
    /// French language code (Canada).
    /// </summary>
    public const string FrenchCanadian = "fr-CA";

    /// <summary>
    /// French language code (France).
    /// </summary>
    public const string French = "fr-FR";

    /// <summary>
    /// Icelandic language code (Iceland).
    /// </summary>
    public const string Icelandic = "is-IS";

    /// <summary>
    /// Portuguese language code (Brazil).
    /// </summary>
    public const string PortugueseBrazil = "pt-BR";

    /// <summary>
    /// Portuguese language code (Portugal).
    /// </summary>
    public const string Portuguese = "pt-PT";

    /// <summary>
    /// Romanian language code (Romania).
    /// </summary>
    public const string Romanian = "ro-RO";

    /// <summary>
    /// Serbian language code (Latin).
    /// </summary>
    public const string SerbianLatin = "sr-Latn-RS";

    /// <summary>
    /// Ukrainian language code (Ukraine).
    /// </summary>
    public const string Ukrainian = "uk-UA";

    /// <summary>
    /// Chinese language code (China).
    /// </summary>
    public const string Chinese = "zh-CN";
}
