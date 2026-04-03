namespace Tests.Constants.GGA;

/// <summary>
/// Contains constant integer values for physical button IDs used in EGM interactions.
/// Organized hierarchically to match button functionality.
/// </summary>
public static class PhysicalButtonIds
{
    public static class CashoutButtons
    {
        public const int CashOutId = 8;
        public const int CashOut = 105;
    }

    public static class GhostButtons
    {
        public const int GhostId = 150;
        public const int Ghost = 302;
    }

    public static class GameplayButtons
    {
        public const int Handle = 103;
        public const int StartGame = 1;
    }

    public static class BetButtons
    {
        public const int MaxBet = 9;
        public const int BetDecrement = 12;
        public const int RepeatBet = 7;
        public const int BetIncrement = 10;
    }

    public static class AutoplayButtons
    {
        public const int PlayNCredits2 = 2;
        public const int StartAutoplayOrOpenConfirmDialog = 504;
    }

    public static class GameRulesButtons
    {
        public const int PlayNCredits3 = 3;
        public const int GameRulesEnter = 200;
    }

    public static class GambleButtons
    {
        public const int PlayNCredits4 = 4;
        public const int EnterGamble = 600;
    }
}
