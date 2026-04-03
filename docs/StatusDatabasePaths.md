# Referencing StatusDatabasePaths.cs

This guide explains how to correctly reference paths in `StatusDatabasePaths.cs`.

---

## Referencing Path Constants in Code

`StatusDatabasePaths` uses **nested static classes** to group related constants by domain. Every constant must be qualified with its nested class name — there are **no top-level constants** on `StatusDatabasePaths` itself.

### Structure

```csharp
public static class StatusDatabasePaths
{
    public static class GameStatus        // ← nested class
    {
        public const string ChangeDenomInProgress = ...;
    }

    public static class BankStatus        // ← nested class
    {
        public const string PlayableMoney = ...;
    }

    public static class ConfigurationStatus  // ← nested class
    {
        public const string DenomInformationsConfig = ...;
    }
    // ... many more nested classes
}
```

### Correct usage

```csharp
// CORRECT — always qualify with the nested class
StatusDatabasePaths.GameStatus.ChangeDenomInProgress
StatusDatabasePaths.BankStatus.PlayableMoney
StatusDatabasePaths.ConfigurationStatus.DenomInformationsConfig
```

### Incorrect usage

```csharp
// WRONG — these do not exist on the top-level class
StatusDatabasePaths.ChangeDenomInProgress      // CS0117
StatusDatabasePaths.PlayableMoney              // CS0117
StatusDatabasePaths.DenomInformationsConfig    // CS0117
```

### Quick reference: which nested class to use

| Property | Nested class |
|---|---|
| `ChangeDenomInProgress` | `GameStatus` |
| `PlayableMoney` | `BankStatus` |
| `DenomInformationsConfig`, `DenomConfig` | `ConfigurationStatus` |
| `IsLanguageMenuOpen` | `MultiLanguageStatus` |
| `BankMeter`, `IsCashOutOfferable` | `BankStatus` |
| `GameCycleActive`, `DisplayState` | `GameStatus` |
| `SpinCounter`, `NumSpins` | `FreeGameStatus` |
| `IsActive` (gamble) | `GambleStatus` |
| `RunningFeatures` | `GameFlowStatus` |
| `OpenPopUps` | `PopUpStatus` |

> **Rule:** When in doubt, search `StatusDatabasePaths.cs` for the property name and read the surrounding nested class name. Never guess — always read the file.
