namespace Tests.Shared.Models;

#region SnippetData

/// <summary>
/// Contains all data collected from parsing and uploading XML snippet files.
/// Aggregates snippet names, expected wins, reel configurations, AVVs, XML content, and bet levels.
/// </summary>
public class SnippetData
{
    #region Properties

    /// <summary>
    /// List of snippet names collected from all XML files.
    /// </summary>
    public List<string> Snippets { get; } = [];

    /// <summary>
    /// List of expected win values for each snippet.
    /// </summary>
    public List<long> ExpectedWin { get; } = [];

    /// <summary>
    /// List of reel configurations for each snippet.
    /// </summary>
    public List<List<int>> AllSnippetReels { get; } = [];

    /// <summary>
    /// List of AVV identifiers for each snippet.
    /// </summary>
    public List<string> Avvs { get; } = [];

    /// <summary>
    /// List of XML content strings for each file.
    /// </summary>
    public List<string> XmlContent { get; } = [];

    /// <summary>
    /// List of bet levels for each snippet, if available.
    /// </summary>
    public List<string>? BetLevels { get; } = [];

    #endregion

    #region Public Methods

    /// <summary>
    /// Adds data from a single XML file to the overall test data.
    /// </summary>
    /// <param name="fileData">The parsed data from one XML snippet file.</param>
    public void AddFileData(XmlFileData fileData)
    {
        Snippets.AddRange(fileData.Snippets);
        ExpectedWin.AddRange(fileData.ExpectedWin);
        AllSnippetReels.AddRange(fileData.AllSnippetReels);
        for (var i = 0; i < fileData.Snippets.Count; i++)
        {
            Avvs.Add(fileData.Avv!);
            if (fileData.BetLevels != null)
            {
                BetLevels!.AddRange(fileData.BetLevels);
            }
        }
        XmlContent.Add(fileData.XmlContent);
    }

    /// <summary>
    /// Gets the total number of snippets across all files.
    /// </summary>
    public int Count => Snippets.Count;

    #endregion
}

#endregion

#region XmlFileData

/// <summary>
/// Contains data parsed from a single XML snippet file.
/// Includes AVV, category, snippet names, expected wins, reel configurations, XML content, and bet levels.
/// </summary>
public class XmlFileData
{
    #region Properties

    /// <summary>
    /// The AVV identifier for the snippet file.
    /// </summary>
    public string? Avv { get; set; }

    /// <summary>
    /// The current category name for the snippet file.
    /// </summary>
    public string? CurrentCategory { get; set; }

    /// <summary>
    /// List of snippet names in the file.
    /// </summary>
    public List<string> Snippets { get; } = [];

    /// <summary>
    /// List of expected win values for each snippet.
    /// </summary>
    public List<long> ExpectedWin { get; } = [];

    /// <summary>
    /// List of reel configurations for each snippet.
    /// </summary>
    public List<List<int>> AllSnippetReels { get; } = [];

    /// <summary>
    /// The raw XML content of the snippet file.
    /// </summary>
    public string XmlContent { get; set; } = string.Empty;

    /// <summary>
    /// List of bet levels for each snippet, if available.
    /// </summary>
    public List<string> BetLevels { get; set; } = [];

    #endregion
}

#endregion
