# Theme Registry Check Test

This test validates that game theme configuration and registry data comply with internal standards and Matrix platform requirements.

<br>

## TLDR - Quick Start

**Required before running:**

1. Configure `appsettings.json` with the game build directory path.

2. The game build directory must be accessible and contain valid theme registry and localization files.

3. **Note:** ZIP files are not supported - extract the game build first. `"\\\\engfile6\\transfer\\PublicDrop\\LincolnK\\Filter\\MysticRiseJewelFairy"` or `"C:\\GameBuilds\\MysticRiseJewelFairy"`

4. Network access to the Matrix API for theme compliance validation.

**To run:**

1. Open Test Explorer (`Test > Test Explorer`) in Visual Studio or the Testing tab in VSCode
2. Locate `ValidateThemeRegistriesTest.ThemeRegCheck`
3. Click the play button to run

<br>

## Overview

The **Theme Registry Check (ThemeRegCheck) Test** is an automated validation suite that ensures game themes comply with naming standards and Matrix requirements. It performs comprehensive validation across multiple compliance categories including:

- **Theme ID Uniqueness**: Ensures all theme IDs are unique and share the same base ID
- **SAP Theme ID Consistency**: Validates SAP IDs are consistent across theme registry files and match Matrix objects
- **Localization Consistency**: Checks that THEME_NAME matches SBX:SHORT_DESCRIPTION in localization files
- **Matrix Localization Match**: Theme names in localization files match Matrix SBX Product Descriptions
- **Matrix Compliance**: Validates all Matrix SBX descriptions are ≤28 characters
- **Bidirectional Theme Validation**: Ensures all local themes exist in Matrix and vice versa

The test collects all validation errors and provides a comprehensive report, allowing developers to see all compliance issues at once.

---

<br>

## Requirements

The game build must have:
- Valid theme registry files (`.xthemereg` files) in the appropriate directory
- Localization files for each language with proper THEME_NAME and SBX:SHORT_DESCRIPTION fields
- Network connectivity to the Matrix API for cross-validation
- Proper file structure matching GGA platform conventions

---

<br>

## Configuration Setup

### Configure `appsettings.json`

Located at: `Tests/appsettings.json`

```json
"GameBuildSettings": {
  "Directory": "\\path\\to\\game\\build\\directory"
}
```

#### Configuration Keys

| Key | Description | Example | Required |
|-----|-------------|---------|----------|
| `GameBuildSettings:Directory` | Path to the extracted game build directory containing theme registry and localization files. **Note:** ZIP files are not supported - extract the game build first. | `"\\\\engfile6\\transfer\\PublicDrop\\LincolnK\\Filter\\MysticRiseJewelFairy"` or `"C:\\GameBuilds\\MysticRiseJewelFairy"` | ✅ Yes |

<br>

### Directory Structure Requirements

The game build directory must contain the following structure for theme validation:

```
MysticRiseJewelFairy/
├── Registries/
│   ├── *.xthemereg                     # Theme registration files (XML format)
│   └── [other registry files]
└── EGMResources/
    └── LocalizedThemeContent/
        ├── [Theme]/
        │   ├── [LanguageCode]/
        │   │   ├── *.xlocalization
        │   │   └── ...
        │   └── ...
        └── ...
```

**Example for stacked themes:**

```
GameBuildDirectory/
├── Registries/
│   ├── [SubTheme1]/
│   │   ├── *.xthemereg
│   │   └── ...
│   ├── [SubTheme2]/
│   │   ├── *.xthemereg
│   │   └── ...
│   └── ...
└── EGMResources/
    └── LocalizedThemeContent/
        ├── [SubTheme1]/
        │   ├── [LanguageCode]/
        │   │   ├── *.xlocalization
        │   │   └── ...
        │   └── ...
        ├── [SubTheme2]/
        │   ├── [LanguageCode]/
        │   │   ├── *.xlocalization
        │   │   └── ...
        │   └── ...
        └── ...
```

### Theme Registry File Format

Theme registry files (`.xthemereg`) must contain valid XML with the following structure:

```xml
  <ThemeNameKey>THEME_NAME</ThemeNameKey>
  <BinRegistry>Registries/B009MRY.xbinreg</BinRegistry>
  <ReportRegistry>Registries/R009MRY.xreportreg</ReportRegistry>
  <G2SThemeId>Game020009MRYP01</G2SThemeId>
  <SAPThemeId>MRY</SAPThemeId>
  <Type>Slot</Type>
  <AccountingType>LegacyCasinoGame</AccountingType>
  <ResourceDirectory>EGMResources/LocalizedThemeContent/MysticRiseJewelFairy</ResourceDirectory>
  ...
  <SupportedCultures>
    <Culture>en-US</Culture>
    <Culture>es-ES</Culture>
  </SupportedCultures>
  ...
```

### Localization File Format

Localization files (`.xlocalization`) must contain THEME_NAME and SBX:SHORT_DESCRIPTION entries:

```xml
  <F2LLocalizationTableVer1:Resource F2LLocalizationTableVer1:Id="THEME_NAME">
    <F2LLocalizationTableVer1:String>MYSTC RISE JEWEL FAIRY 243W</F2LLocalizationTableVer1:String>
  </F2LLocalizationTableVer1:Resource>
  <F2LLocalizationTableVer1:Resource F2LLocalizationTableVer1:Id="SBX:SHORT_DESCRIPTION">
    <F2LLocalizationTableVer1:String>MYSTC RISE JEWEL FAIRY 243W</F2LLocalizationTableVer1:String>
  </F2LLocalizationTableVer1:Resource>
  ...
```
---

<br>

## Running the Test

### Using Visual Studio

1. Open Test Explorer (`Test > Test Explorer` in the menu)
2. Locate `ValidateThemeRegistriesTest.ThemeRegCheck`
3. Right-click and select "Run"
4. View results in Test Explorer; expand to see error details

### Using VSCode

**Option 1 - Editor Shortcuts:**
1. Open the test file `ValidateThemeRegistriesTest.cs` (location: `Tests/Features/ThemeRegCheck/ValidateThemeRegistriesTest.cs`)
2. Click the green play button ("Run Test") above the `[Test]` method
3. View results in the Test Explorer panel

**Option 2 - Test Explorer:**
1. Open the Testing tab (beaker icon in the Activity Bar on the left)
2. Find `ValidateThemeRegistriesTest.ThemeRegCheck` in the list
3. Click the play button next to the test name
4. View results in the Testing panel

### Using Command Line

```bash
dotnet test --filter "ValidateThemeRegistriesTest"
```

---

<br>

## Test Execution Flow

The test executes the following validation workflow:

### 1. **Load Game Data**
   - Reads theme registry files from the game build directory
   - Loads localization files for all configured languages
   - Retrieves theme data from the Matrix API

### 2. **Execute Validation Categories**

   **SAP Theme ID Checks:**
   - Validates all SAP theme IDs in registry files are identical (same root theme)
   - Verifies local root SAP theme ID matches Matrix root object's SAP ID
   - Confirms sub-theme SAP IDs match Matrix connected sub-theme objects (multi-theme games)

   **Localization Consistency Checks:**
   - For each language, verifies `THEME_NAME` matches `SBX:SHORT_DESCRIPTION`
   - Compares local THEME_NAME against Matrix SBX Product Descriptions

   **Matrix SBX Length Checks:**
   - Validates each Matrix SBX Product Description does not exceed 28 characters

   **Matrix to Local Theme Validation:**
   - Ensures all Matrix ASCENT THEME objects have corresponding local theme files
   - Ensures all local themes exist in Matrix (bidirectional validation)

   **Theme ID Uniqueness Checks:**
   - Verifies all theme IDs are unique
   - Validates all base theme IDs (portion before underscore) are identical

### 3. **Generate Report**
   - Collects all validation errors, warnings, and success messages
   - Creates a formatted report with categorized validation results
   - Outputs detailed feedback to the test runner console

### 4. **Assertion**
   - Test fails if any validation errors are found
   - Warnings are informational and do not cause test failure
   - Test passes only if all validation checks succeed

---

<br>

## Understanding Validation Results

### Report Output

The test generates a comprehensive report that includes:

```
=== Theme Registration Check Report ===

Validation Results:
  ✓ SAP Root Theme Match (Passed)
  ✓ Localization Consistency (Passed)
  ✓ Matrix SBX Length (Passed)
  ✗ Matrix to Local Theme Existence (Failed)
  ✓ Theme ID Uniqueness (Passed)

Errors: 1
├─ [MatrixToLocalThemeExistence] Theme 'MYTHEME_SUB' exists in Matrix but not in local registry

Warnings: 0

Success: 4
├─ All local SAP Theme IDs match
├─ Local root SAP Theme ID matches Matrix root object
├─ All Matrix SBX descriptions are within 28 character limit
└─ All theme IDs are unique
```

### Validation Categories

| Category | Purpose | Failure Examples |
|----------|---------|------------------|
| **Theme ID Validation** | Theme IDs are not unique OR base theme IDs don't match | ThemeId: `Game02000CRDUP01_RDW` appears in more than one .xthemereg file, or baseId: `Game02000CRDUP01` is not the same root theme for all subthemes |
| **Localization File Consistency** | THEME_NAME doesn't match SBX:SHORT_DESCRIPTION within a localization file | In `MysticRiseJewelFairy.xlocalization`: THEME_NAME = "MYSTC RISE JEWEL FAIRY 243W" but SBX:SHORT_DESCRIPTION = "MYSTC RISE JEWEL FAIRY" |
| **SAP Root Theme Match** | Local root SAP theme ID doesn't match Matrix root object SAP ID | T009MRY.xthemereg has SAPThemeId `MRY` but Matrix root theme shows `RDU` |
| **SAP Sub Theme Match** | Local sub-theme SAP IDs don't match Matrix connected sub-theme objects | Local files have SAPThemeIds `[RDU, RDU]` but Matrix connected themes show `[RDZ, RDW]` |
| **Matrix Localization Match** | Theme names in localization files don't match Matrix SBX Product Descriptions | Localization file has "MYSTC RISE JEWEL FAIRY" but Matrix SBX description is "MYSTC RISE JEWEL FAIRY 243W" |
| **Matrix SBX Length** | Matrix SBX Product Description exceeds 28 characters (regulatory limit) | Matrix SBX description is "MYSTICAL RISE JEWEL FAIRY 243W" (30 characters > 28 limit) |
| **Matrix to Local Theme Existence** | Matrix ASCENT THEME objects don't have corresponding local theme files | Matrix shows 3 ASCENT THEME objects but only 1 local .xthemereg file exists |
| **Unexpected Error** | An unexpected error occurred during validation | Unable to read .xthemereg, XML parsing fails, Matrix API timeout |

---

<br>

## Troubleshooting

### Issue: "GameBuildSettings not found in configuration"

**Cause:** The `GameBuildSettings` section is missing from `appsettings.json`

**Solution:** Add the section to `appsettings.json`:
```json
"GameBuildSettings": {
  "Directory": "path/to/game/build"
}
```

### Issue: "No file with extension '.xthemereg' was found"

**Cause:** Theme registry files don't exist in the expected location

**Solution:** 
- Verify the game build directory path is correct
- Ensure `Registries/` subdirectory exists and contains `.xthemereg` files
- Check file spelling and extension

### Issue: "Localization file not found"

**Cause:** Missing `EGMResources/LocalizedThemeContent/` directory or missing `.xlocalization` files

**Solution:**
- Verify `EGMResources/LocalizedThemeContent/` directory exists in game build
- Check that language subdirectories (e.g., `en-US`, `es-ES`) exist
- Ensure each language has a `.xlocalization` file

### Issue: "Matrix API connection error"

**Cause:** Network connectivity issue or Matrix API unavailable

**Solution:**
- Verify network connectivity
- Check Matrix API endpoint is accessible
- Verify authentication credentials if required
- Contact platform team for API availability

### Issue: Test fails with validation errors

**Solution:**
1. Review the detailed error report in test output
2. Identify which validation category failed
3. Correct the issue in theme registry or localization files
4. Re-run the test to confirm resolution

---

<br>

## Best Practices

1. **Run Before Release**: Execute this test as part of your pre-release validation
2. **Fix All Errors**: Don't ignore errors; they indicate regulatory or platform non-compliance
3. **Keep Strings Consistent**: Synchronize THEME_NAME and SBX:SHORT_DESCRIPTION immediately
6. **Review Reports**: Always review the complete validation report descriptions, not just the pass/fail result

---
