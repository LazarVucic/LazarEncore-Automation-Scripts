namespace Tests.Providers;

using Facades;
using Interfaces;

/// <summary>
/// Provides game information and metadata from the GGA Info module.
/// </summary>
/// <param name="ggaInfoFacade">Facade for querying GGA Info module.</param>
public class GameInfoProvider(GGAInfoFacade ggaInfoFacade) : IProvider
{
    #region Constants

    // JSON property names:
    private const string ProjectDescriptionKey = "ProjectDescription";

    #endregion

    #region Public Methods

    /// <summary>
    /// Retrieves the project description (theme name) from game info.
    /// </summary>
    /// <returns>The project description string.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when game info retrieval fails or ProjectDescription is not found.
    /// </exception>
    public async Task<string> GetProjectDescriptionAsync()
    {
        var gameInfo = await ggaInfoFacade.GetGameInfoAsync()
            ?? throw new InvalidOperationException("Failed to retrieve game info from GGA.");
        
        return gameInfo[ProjectDescriptionKey]?.GetValue<string>()
            ?? throw new InvalidOperationException("ProjectDescription not found in game info.");
    }

    #endregion
}
