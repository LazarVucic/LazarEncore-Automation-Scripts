# PGO Capture Test

This test generates screenshots required to be checked into the Program Graphics Object (PGO) in Matrix for game submission.

<br>

## TLDR - Quick Start

**Required before running:**

1. Configure `appsettings.json` with correct paths and connection settings.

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

---

<br>

## Configuration Setup

### 1. Configure `appsettings.json`

Located at: `Tests/appsettings.json`

```json
{
  "ConnectionSettings": {
    "Address": "localhost",
    "UtpPort": 5780
  },
  "PGOSettings": {
    "ScreenshotsDirectory": "C:\\Screenshots\\",
    "SnippetDirectory": "C:\\Snippets\\",
    "GameType": "Slots",
    "EnabledLanguages": [ "en-US", "es-ES" ],
    "EgmConfigurationFilePath": "Configuration\\PGO\\pgo_egm_configuration.yml"
  }
}
```

#### Configuration Keys

| Key | Description | Example | Required |
|-----|-------------|---------|----------|
| `ConnectionSettings:Address` | Host address | `"localhost"` , `"127.0.0.1"` | ✅ Yes |
| `ConnectionSettings:UtpPort` | UTP port number | `5780` | ✅ Yes |
| `PGOSettings:ScreenshotsDirectory` | Output directory for screenshots | `"C:\\Screenshots\\"` | ✅ Yes |
| `PGOSettings:SnippetDirectory` | Directory containing XML snippet files | `"C:\\Snippets\\"` | ✅ Yes |
| `PGOSettings:GameType` | Game type identifier (Required for screenshot naming) | `"Slots"`, `"Poker"`, etc. | ✅ Yes |
| `PGOSettings:EnabledLanguages` | Array of language codes to test | `[ "en-US", "es-ES" ]` | ⬜ Optional (for `ConfigureEgmFromColdBootAndCapturePGO` test) |
| `PGOSettings:EgmConfigurationFilePath` | Path to PGO-specific EGM configuration file | `"Configuration\\PGO\\pgo_egm_configuration.yml"` | ⬜ Optional (for `ConfigureEgmFromColdBootAndCapturePGO` test) |

<br>

### 2. XML Snippet Files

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

- Retrieves all enabled languages from the game
- For each language:
  - Selects the language
  - For each XML snippet file (each representing a denomination):
    - Parses snippet data
    - Selects the correct denomination
    - **Captures Game Rules screenshots**
    - **Captures Base Game screenshot**
    - **Captures Bonus Game screenshot** (after seeding snippet)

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
        │       ├── GameRules_MyTheme_en-US_Screen01.jpg
        │       ├── GameRules_MyTheme_en-US_Screen02.jpg
        │       └── ...
        ├── BaseGame\
        │   └── SnippetName1\
        │       ├── VRG_MyTheme_en-US_BaseScreen01.jpg
        │       └── TopDisplay_MyTheme_Themed_Meter_Base_en-US.jpg
        └── BonusGame\
            └── SnippetName1\
                ├── VRG_MyTheme_en-US_BonusScreen01.jpg
                └── TopDisplay_MyTheme_Themed_Meter_Bonus_en-US.jpg
```


---
