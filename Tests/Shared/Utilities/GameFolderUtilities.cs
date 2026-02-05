namespace Tests.Shared.Utilities;

/// <summary>
/// Utility methods for navigating game folder structures and locating specific files for theme registration and localization validation.
/// </summary>
public static class GameFolderUtilities
{
    /// <summary>
    /// Gets a dictionary mapping each language folder path to its .xlocalization file path for a given theme directory.
    /// Validates that all expected language folders exist and that there are no extra folders.
    /// </summary>
    /// <param name="themeDirectory">The path to the theme's root directory (e.g., RDW, RDZ).</param>
    /// <param name="languages">A list of expected language codes (e.g., "en-US", "es-ES").</param>
    /// <returns>A dictionary where the key is the language folder path and the value is the .xlocalization file path.</returns>
    /// <exception cref="DirectoryNotFoundException">Thrown if the theme directory does not exist.</exception>
    /// <exception cref="InvalidOperationException">Thrown if there are missing or extra language folders.</exception>
    /// <exception cref="FileNotFoundException">Thrown if a .xlocalization file is missing in any language folder.</exception>
    public static Dictionary<string, string> GetXLocalizationFilePaths(string themeDirectory, List<string> languages)
    {
        var xLocalizationFiles = new Dictionary<string, string>();
        var languageSet = new HashSet<string>(languages);

        if (!Directory.Exists(themeDirectory))
            throw new DirectoryNotFoundException($"{themeDirectory} directory not found");

        var subdirs = Directory.EnumerateDirectories(themeDirectory).Select(Path.GetFileName).ToList();
        var subdirSet = new HashSet<string>(subdirs!);

        // Check for missing or extra language folders
        var missing = languageSet.Except(subdirSet).ToList();
        var extra = subdirSet.Except(languageSet).ToList();

        if (missing.Count > 0)
            throw new InvalidOperationException($"Missing language folders in '{themeDirectory}': {string.Join(", ", missing)}");
        if (extra.Count > 0)
            throw new InvalidOperationException($"Extra language folders in '{themeDirectory}': {string.Join(", ", extra)}");

        // For each language, get the .xlocalization file
        foreach (var lang in languages)
        {
            var langFolder = Path.Combine(themeDirectory, lang);
            var xLocalizationFile = Directory.EnumerateFiles(langFolder, GameLocalizationFileExtensions.XLocalizationFilePattern).FirstOrDefault();
            if (xLocalizationFile != null)
                xLocalizationFiles[langFolder] = xLocalizationFile;
            else
                throw new FileNotFoundException($"No .xlocalization file found in {langFolder}");
        }
        return xLocalizationFiles;
    }

    /// <summary>
    /// Gets all .xthemereg file paths from the Registries folder and its subdirectories for a given game base path.
    /// </summary>
    /// <param name="gameBasePath">The root directory of the game files.</param>
    /// <returns>A list of full paths to all .xthemereg files found.</returns>
    /// <exception cref="DirectoryNotFoundException">Thrown if the Registries directory does not exist.</exception>
    /// <exception cref="FileNotFoundException">Thrown if no .xthemereg files are found.</exception>
    public static List<string> GetThemeRegFilePaths(string gameBasePath)
    {
        var registriesDirectory = Path.Combine(gameBasePath, GameFolderPaths.Registries);

        if (!Directory.Exists(registriesDirectory))
            throw new DirectoryNotFoundException($"{registriesDirectory} directory not found");

        var themeRegFiles = FindThemeRegFilesInDirectory(registriesDirectory);

        if (themeRegFiles.Count < 1)
        {
            themeRegFiles = SearchSubdirectoriesForThemeRegFiles(registriesDirectory);

            if (themeRegFiles.Count < 1)
            {
                throw new FileNotFoundException($"No file with extension '{GameRegistryFileExtensions.XThemeRegFilePattern}' was found in {registriesDirectory} or its subdirectories.");
            }
        }

        return themeRegFiles;
    }

    /// <summary>
    /// Finds all .xthemereg files in the specified directory (non-recursive).
    /// </summary>
    /// <param name="directory">The directory to search.</param>
    /// <returns>A list of full paths to .xthemereg files found.</returns>
    private static List<string> FindThemeRegFilesInDirectory(string directory)
    {
        return [.. Directory.EnumerateFiles(directory, GameRegistryFileExtensions.XThemeRegFilePattern)];
    }

    /// <summary>
    /// Searches all subdirectories for .xthemereg files.
    /// </summary>
    /// <param name="parentDirectory">The parent directory containing subdirectories to search.</param>
    /// <returns>A list of full paths to .xthemereg files found in subdirectories.</returns>
    private static List<string> SearchSubdirectoriesForThemeRegFiles(string parentDirectory)
    {
        var themeRegFiles = new List<string>();

        foreach (var folder in Directory.EnumerateDirectories(parentDirectory))
        {
            themeRegFiles.AddRange(Directory.EnumerateFiles(folder, GameRegistryFileExtensions.XThemeRegFilePattern));
        }

        return themeRegFiles;
    }
}