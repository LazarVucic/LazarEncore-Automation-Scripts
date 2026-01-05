namespace Tests.Utilities;

using System.Xml;
using Models;

/// <summary>
/// Parses snippet XML files to extract snippet data, reel positions, and game configuration.
/// </summary>
public static class SnippetXmlParser
{
    #region Constants

    // Snippet type prefix:
    private const string SnippetType = "Automation";
    private const string SnippetNameFormat = "{0}.{1}.{2}";

    // XML element names
    private const string SaeContentElement = "SaeContent";
    private const string CategoryElement = "Category";
    private const string SnippetElement = "Snippet";
    private const string BetSituationElement = "BetSituation";
    private const string ReelElement = "Reel";
    private const string ReelSlotElement = "ReelSlot";

    // XML attribute names
    private const string VariantIdentifierAttr = "VARIANT_IDENTIFIER";
    private const string NameAttr = "name";
    private const string TotalWinAttr = "totalWin";
    private const string BetPerLineAttr = "betperline";
    private const string StopPosAttr = "stop_pos";

    // Error messages
    private const string MissingVariantIdentifierMsg = "Missing VARIANT_IDENTIFIER in {0}";
    private const string MissingCategoryNameMsg = "Missing category name in {0}";
    private const string MissingSnippetNameMsg = "Missing snippet name in {0}";
    private const string MissingTotalWinMsg = "Missing totalWin in {0}";
    private const string InvalidTotalWinMsg = "Invalid totalWin value in {0}";
    private const string MissingStopPosMsg = "Missing stop_pos in {0}";
    private const string InvalidStopPosMsg = "Invalid stop_pos value in {0}";

    #endregion

    #region Public Methods

    /// <summary>
    /// Parses a snippet XML file and returns the snippet name in format "Automation.Category.SnippetName".
    /// </summary>
    /// <param name="filePath">The path to the XML file.</param>
    /// <returns>The snippet name found in the file.</returns>
    /// <exception cref="InvalidOperationException">Thrown when category or snippet name is missing.</exception>
    public static string ParseSnippetName(string filePath)
    {
        string? category = null;
        
        using var xmlReader = XmlReader.Create(filePath);
        while(xmlReader.Read())
        {
            if(xmlReader.NodeType != XmlNodeType.Element) continue;

            switch(xmlReader.LocalName)
            {
                case CategoryElement:
                    category = xmlReader.GetAttribute(NameAttr)
                        ?? throw new InvalidOperationException($"Missing category name in {Path.GetFileName(filePath)}");
                    break;

                case SnippetElement:
                    var snippetName = xmlReader.GetAttribute(NameAttr)
                        ?? throw new InvalidOperationException($"Missing snippet name in {Path.GetFileName(filePath)}");
                    return string.Format(SnippetNameFormat, SnippetType, category, snippetName);
            }
        }

        throw new InvalidOperationException($"No snippet found in {Path.GetFileName(filePath)}");
    }

    /// <summary>
    /// Parses a snippet XML file and returns an XmlFileData object containing all snippets, expected wins, and reel stops in the file.
    /// </summary>
    /// <param name="file">The path to the XML file.</param>
    /// <returns>XmlFileData with all snippet data from the file.</returns>
    public static XmlFileData ParseXmlFile(string file)
    {
        var xmlData = new XmlFileData
        {
            XmlContent = File.ReadAllText(file)
        };

        string? category = null;
        List<int>? currentReels = null;
        var hasFoundReels = false;
        List<string> betLevels = [];

        using var xmlReader = XmlReader.Create(file);
        while(xmlReader.Read())
        {
            if(xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement) continue;

            switch((xmlReader.NodeType, xmlReader.LocalName))
            {
                case (XmlNodeType.Element, SaeContentElement):
                    xmlData.Avv = xmlReader.GetAttribute(VariantIdentifierAttr)
                        ?? throw new InvalidOperationException(string.Format(MissingVariantIdentifierMsg, Path.GetFileName(file)));
                    break;

                case (XmlNodeType.Element, CategoryElement):
                    category = xmlReader.GetAttribute(NameAttr)
                        ?? throw new InvalidOperationException(string.Format(MissingCategoryNameMsg, Path.GetFileName(file)));
                    xmlData.CurrentCategory = category;
                    break;

                case (XmlNodeType.Element, SnippetElement):
                    currentReels = [];
                    hasFoundReels = false;
                    var snippetName = xmlReader.GetAttribute(NameAttr)
                        ?? throw new InvalidOperationException(string.Format(MissingSnippetNameMsg, Path.GetFileName(file)));
                    var totalWinAttr = xmlReader.GetAttribute(TotalWinAttr)
                        ?? throw new InvalidOperationException(string.Format(MissingTotalWinMsg, Path.GetFileName(file)));

                    if(!long.TryParse(totalWinAttr, out var totalWin))
                        throw new InvalidOperationException(string.Format(InvalidTotalWinMsg, Path.GetFileName(file)));

                    xmlData.Snippets.Add(string.Format(SnippetNameFormat, SnippetType, category, snippetName));
                    xmlData.ExpectedWin.Add(totalWin);
                    break;

                case (XmlNodeType.Element, BetSituationElement):
                    betLevels.Add(xmlReader.GetAttribute(BetPerLineAttr)!);
                    break;

                case (XmlNodeType.Element, ReelElement) when !hasFoundReels:
                    var stopPosAttr = xmlReader.GetAttribute(StopPosAttr)
                        ?? throw new InvalidOperationException(string.Format(MissingStopPosMsg, Path.GetFileName(file)));
                    if(!int.TryParse(stopPosAttr, out var stopPos))
                        throw new InvalidOperationException(string.Format(InvalidStopPosMsg, Path.GetFileName(file)));
                    currentReels!.Add(stopPos);
                    break;

                case (XmlNodeType.EndElement, ReelSlotElement):
                    hasFoundReels = true;
                    break;

                case (XmlNodeType.EndElement, SnippetElement):
                    xmlData.AllSnippetReels.Add(currentReels!);
                    break;
            }
        }
        xmlData.BetLevels = betLevels;
        return xmlData;
    }

    /// <summary>
    /// Loads and aggregates snippet data from an XML file.
    /// </summary>
    /// <param name="file">The path to the XML file.</param>
    /// <returns>SnippetData containing aggregated data from the file.</returns>
    public static SnippetData LoadSnippetData(string file)
    {
        var snippetData = new SnippetData();
        snippetData.AddFileData(ParseXmlFile(file));
        return snippetData;
    }

    /// <summary>
    /// Parses the XML file to extract the first set of bonus reel stops that differ from the initial set.
    /// </summary>
    /// <param name="file">The path to the XML file.</param>
    /// <returns>
    /// A list of integers representing the first set of bonus reel stops that differ from the initial set,
    /// or null if no differing set is found.
    /// </returns>
    public static List<int>? GetBonusReelsFromXml(string file)
    {
        List<int>? firstReelStops = null;
        var insideSnippet = false;

        using var xmlReader = XmlReader.Create(file);
        while (xmlReader.Read())
        {
            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == SnippetElement)
            {
                insideSnippet = true;
            }
            else if (insideSnippet && xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == ReelSlotElement)
            {
                var reelStops = new List<int>();
                using (var subTree = xmlReader.ReadSubtree())
                {
                    while (subTree.Read())
                    {
                        if (subTree.NodeType == XmlNodeType.Element && subTree.LocalName == ReelElement)
                        {
                            var stopPosAttr = subTree.GetAttribute(StopPosAttr);
                            if (stopPosAttr != null && int.TryParse(stopPosAttr, out var stopPos))
                            {
                                reelStops.Add(stopPos);
                            }
                        }
                    }
                }
                if (reelStops.Count > 0)
                {
                    if (firstReelStops == null)
                    {
                        firstReelStops = reelStops;
                    }
                    else if (!reelStops.SequenceEqual(firstReelStops))
                    {
                        return reelStops;
                    }
                }
            }
            else if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.LocalName == SnippetElement)
            {
                insideSnippet = false;
            }
        }
        return null;
    }

    #endregion
}