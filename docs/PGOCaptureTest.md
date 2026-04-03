# PGO Capture Test

This test generates screenshots required to be checked into the Program Graphics Object (PGO) in Matrix for game submission.

<br>

## TLDR - Quick Start

**Required before running:**

1. Configure `appsettings.json` with connection settings and `PgoSettings.json` with PGO-specific paths and options.

2. Place XML snippet files in the `SnippetDirectory`.

3. Game must be running with credits.

4. GGA.UTP.Framework 2.3.0 capability

5. (Optional, for full EGM config automation) If you want to test with different EGM configurations and cold boot, use the `ConfigureEgmFromColdBootAndCapturePGO` test. This will:
  - Apply the specified EGM configuration from `Configuration/PGO/pgo_egm_configuration.yml`
  - Run the full PGO capture workflow. See the `[TestCaseSource]` and helper methods in `PGOCaptureTest.cs` for details.

<br>

## Overview

The **PGOCaptureTest** is an automated test that captures Program Graphic Object (PGO) screenshots for gaming content. It processes all enabled languages and every denomination with a corresponding XML snippet file, generating organized screenshot collections for:

- Game Rules screens
- Base Game outcomes
- Bonus Game outcomes (with specific reel positions from XML snippets)

Screenshots are saved in a structured directory format organized by game type, language, and denomination.

---

<br>

## Game Requirements

Game must have:
- Game rules screens
- Bonus game features
- GGA.UTP.Framework v2.3.0

<br>

## Screenshot Capture Method

The test will automatically select the best available screenshot capture method at runtime:

1. **UTP (preferred)** — Uses the UTP Screenshot module if `GGA.UTP.Framework v2.3.0` or later is detected. No EGM connection is required.
2. **EgmClientsLite (fallback)** — If the UTP Screenshot module is unavailable or below the required version, the test falls back to EgmClientsLite for screenshot capture. **This requires the test to be run directly on or connected to an EGM.**

> **Note for testers:** If you see the message _"Falling back to EgmClientsLite"_ in the test output, ensure you are running the test with an active EGM connection. The test will fail to build screenshots if neither capture method is available.

---

<br>

## Configuration Setup

### 1. Configure `appsettings.json`

Located at: `Tests/appsettings.json`

Contains connection settings only:

```json
{
  "ConnectionSettings": {
    "Address": "localhost",
    "UtpPort": 5780
  }
}
```

| Key | Description | Example | Required |
|-----|-------------|---------|----------|
| `ConnectionSettings:Address` | Host address | `"localhost"` , `"127.0.0.1"` | ✅ Yes |
| `ConnectionSettings:UtpPort` | UTP port number | `5780` | ✅ Yes |

<br>

### 2. Configure `PgoSettings.json`

Located at: `Tests/PgoSettings.json`

Contains all PGO-specific settings:

```json
{
  "ScreenshotsDirectory": "C:\\Screenshots\\",
  "SnippetDirectory": "C:\\Snippets\\",
  "GameType": "Slots",
  "EnabledLanguages": [ "en-US", "es-ES" ],
  "PaytableDescriptors": {
    "AVV071064": "5R80C",
    "AVV071089": "5R8C"
  },
  "EgmConfigurationFilePath": "Configuration\\PGO\\pgo_egm_configuration.yml"
}
```

#### Configuration Keys

| Key | Description | Example | Required |
|-----|-------------|---------|----------|
| `ScreenshotsDirectory` | Output directory for screenshots | `"C:\\Screenshots\\"` | ✅ Yes |
| `SnippetDirectory` | Directory containing XML snippet files | `"C:\\Snippets\\"` | ✅ Yes |
| `GameType` | Game type identifier (Required for screenshot naming) | `"Slots"`, `"Poker"`, etc. | ✅ Yes |
| `EnabledLanguages` | Array of language codes to test | `[ "en-US", "es-ES" ]` | ⬜ Optional (for `ConfigureEgmFromColdBootAndCapturePGO` test) |
| `PaytableDescriptors` | Dictionary mapping AVV identifiers to their descriptor strings, appended to screenshot filenames. At startup, the test validates that every listed AVV is currently enabled in the game. | `{ "AVV071064": "5R80C", "AVV071089": "5R8C" }` | ✅ Yes |
| `EgmConfigurationFilePath` | Path to PGO-specific EGM configuration file | `"Configuration\\PGO\\pgo_egm_configuration.yml"` | ⬜ Optional (for `ConfigureEgmFromColdBootAndCapturePGO` test) |

<br>

#### Paytable Descriptors

The `PaytableDescriptors` dictionary maps each paytable AVV to a short descriptor string that is inserted into every screenshot filename for that paytable (e.g. `VRG_MyGame_5R80C-BaseScreen01.jpg`). This makes it easy to distinguish screenshots across paytables that differ in reel or line configuration.

- Every paytable AVV used by the test must have an entry in this dictionary.
- If an AVV is mapped to an empty string (`""`), no descriptor is added to its filenames.
- At test startup, the test validates that **every AVV listed in `PaytableDescriptors` is currently enabled in the game**. If any are missing, the test fails immediately with a clear error message listing the offending AVVs.
- At runtime, when processing each snippet file, the test also validates that the snippet's AVV has an entry in `PaytableDescriptors`. If an AVV is encountered that was not configured, the test throws immediately with a message indicating which AVV to add to `PgoSettings.json`.

<br>

### 3. XML Snippet Files

XML snippets are used to drive the test and ensure comprehensive screenshot coverage for all relevant game content and dynamic text variations. Each snippet represents a specific game state, paytable, or feature scenario to be captured.

**Purpose of Snippets:**

- Ensure screenshots are taken for all dynamic text variations, including payline tables. If there are multiple subpages for paylines, the test will take screenshots of all of them.
- Capture screenshots for each paytable where pays or displayed information differs.
- Capture bonus or feature screenshots that include information not otherwise displayed in the game rules (such as progressive values or special feature outcomes).

**Best Practices:**
- Provide a snippet for each unique paytable, bonus, or feature state that should be documented.
- Ensure snippets cover all language and denomination combinations required for compliance or documentation.
- Name snippets clearly to reflect the scenario or feature they represent (the snippet name is used for organizing screenshots).

**Location:** Place all snippet XML files in the directory specified by `PGOSettings:SnippetDirectory`

**File Format:** Snippet files must be valid XML with the following example structure:

```xml
<?xml version="1.0" encoding="ISO-8859-1" standalone="yes"?>
<SaeContent xmlns="urn:schemas-igt-com:mpt-sae2">
  <Category name="">
    <Snippet name="Test" complete="true">
      <BetSituation lines="100" betperline="1" payment="1" denomcents="1" />
      <NodeInfo game_idx="0" game_arg="0" complete="true">
        <ReelSlot reels="5" rows="3">
          <Reel idx="0" stop_pos="39" />
          <Reel idx="1" stop_pos="11" />
          <Reel idx="2" stop_pos="42" />
          <Reel idx="3" stop_pos="32" />
          <Reel idx="4" stop_pos="16" />
        </ReelSlot>
      </NodeInfo>
    </Snippet>
  </Category>
</SaeContent>
```

### About Snippets Used in the Test

---

<br>

## Running the Test


### Using Visual Studio
1. Open Test Explorer (`Test > Test Explorer`)
2. Locate `PGOCaptureTest.CapturePGO` or `PGOCaptureTest.ConfigureEgmFromColdBootAndCapturePGO` (if using EGM configuration test cases)
3. Right-click and select "Run"


### Using VSCode
**Option 1:**
1. Open the test file `PGOCaptureTest.cs` in the editor
2. Click the green play button ("Run Test") above the `[Test]` method or class
3. View results in the Test Explorer panel

**Option 2:**
1. Open the Testing tab (beaker icon in the Activity Bar on the left)
2. Find `PGOCaptureTest.CapturePGO` or `PGOCaptureTest.ConfigureEgmFromColdBootAndCapturePGO` in the list or dropdown
3. Click the play button next to the test name to run it
4. View results in the Testing panel

---

<br>

## Test Execution Flow

The test executes the following workflow:  


**PGO Capture Workflow** (for each enabled language and for every denomination with a corresponding XML snippet file in the SnippetDirectory):

- Retrieves all enabled languages from the game's configuration
- For each language:
  - Selects the language
  - For each XML snippet file (each representing one denomination/paytable):
    - Parses snippet data (extracts all `<Snippet>` elements and their AVV identifiers)
    - Selects the denomination using the AVV listed in the snippet file
    - Builds the denomination folder name from the theme and the now-active paytable
    - Resets the bonus screenshot counter to `Screen01` for this denomination
    - Uploads the snippet XML file once (all snippets within are available to the game after this single upload)
    - Looks up the paytable descriptor for the AVV in `PaytableDescriptors` — throws immediately if no entry is configured
    - **Captures Game Rules screenshots** using the **first snippet** in the file only
    - **Captures Base Game screenshot** using the **first snippet** in the file only
    - For **each snippet** in the file, **captures a Bonus Game screenshot** (after seeding that snippet):
      - If a feature transition is detected during game completion (e.g. a WheelBonus triggered within a ReSpin bonus), an additional screenshot is automatically captured for each new first-seen feature
      - The bonus screenshot counter is sequential and shared across all snippets within the file (`Screen01`, `Screen02`, `Screen03`, …), then resets to `Screen01` for the next snippet file (next denomination)

> **Note:** A topper (`TopDisplay_`) screenshot is always attempted for every capture — Game Rules, Base Game, and Bonus Game. If the topper screenshots are not required for submission, you will need to manually delete them before submitting.

<br>


**Screenshot Organization**

Screenshots are now organized so that each snippet name is a subfolder inside the game type folder. This ensures all images for a given snippet are grouped together, making navigation and review easier.

Example directory structure after execution:


```text
C:\Screenshots\
└── Language1\
    └── ThemeName\
        ├── GameRules\
        │   └── SnippetName1\
        │       ├── GameRules_MyTheme_5R80C-Screen_01.jpg
        │       ├── GameRules_MyTheme_5R80C-Screen_02.jpg
        │       └── ...
        ├── BaseGame\
        │   └── SnippetName1\
        │       ├── VRG_MyTheme_5R80C_Base-Screen01.jpg
        │       └── TopDisplay_MyTheme_5R80C_Base.jpg
        └── BonusGame\
            ├── SnippetName1\           ← First snippet: Snippet1 (no sub-bonus)
            │   ├── VRG_MyTheme_5R80C_Bonus-Screen01.jpg
            │   └── TopDisplay_MyTheme_5R80C_Bonus-Screen01.jpg
            └── SnippetName2\           ← Second snippet: Snippet2 (WheelBonus sub-bonus triggered)
                ├── VRG_MyTheme_5R80C_Bonus-Screen02.jpg      ← initial bonus capture
                ├── TopDisplay_MyTheme_5R80C_Bonus-Screen02.jpg
                ├── VRG_MyTheme_5R80C_Bonus-Screen03.jpg      ← sub-bonus capture (e.g. WheelBonus)
                └── TopDisplay_MyTheme_5R80C_Bonus-Screen03.jpg
```


---
