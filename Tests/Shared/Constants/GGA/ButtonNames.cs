namespace Tests.Shared.Constants.GGA;

/// <summary>
/// Contains constant string values for button names used in EGM interactions.
/// Organized hierarchically to match button functionality.
/// </summary>
public static class ButtonNames
{
    public static class GameplayButtons
    {
        public const string StartGame = "StartGame";
        public const string HoldAndSpinPressToSpin = "HoldAndSpinPressToSpin";
    }

    public static class GambleButtons
    {
        public const string TakeWinImmediately = "TakeWinImmediately";
        public const string EnterGamble = "EnterGamble";
        public const string Heart = "Heart";
        public const string Diamond = "Diamond";
        public const string Spade = "Spade";
        public const string Club = "Club";
        public const string Black = "Black";
        public const string Red = "Red";
        public const string Increase = "Increase";
        public const string Decrease = "Decrease";
    }

    public static class CashInButtons
    {
        public const string AddCredits = "AddCredits";
    }

    public static class CashoutButtons
    {
        public const string CashOut = "CashOut";
        public const string CashOutConfirm = "CashOutConfirm";
    }

    public static class GameRulesButtons
    {
        public const string GameRulesPaylinesNextPage = "GameRulesPaylinesNextPage";
        public const string GameRulesNextPage = "GameRulesNextPage";
    }

    public static class LanguageButtons
    {
        public const string LanguageMenu = "Language";
        private const string LanguageButtonFormat = "Language{0}{1}";

        /// <summary>
        /// Gets the language button name based on the provided flag code.
        /// </summary>
        /// <param name="flag">The language flag code (e.g., "EN", "ES").</param>
        /// <returns>The formatted button name (e.g., "LanguageEn", "LanguageEs").</returns>
        public static string GetLanguageButtonName(string flag)
        {
            if (string.IsNullOrWhiteSpace(flag) || flag.Length < 2)
                throw new ArgumentException("Flag code must be at least 2 characters.", nameof(flag));

            return string.Format(LanguageButtonFormat, char.ToUpper(flag[0]), char.ToLower(flag[1]));
        }
    }

    public static class DenomButtons
    {
        private const string DenomButtonFormat = "Denom{0}";

        /// <summary>
        /// Creates a denomination button name for the specified index.
        /// </summary>
        /// <param name="index">The 1-based denomination index.</param>
        /// <returns>The formatted denomination button name.</returns>
        public static string GetDenomButtonName(int index)
        {
            return string.Format(DenomButtonFormat, index);
        }
    }
}
