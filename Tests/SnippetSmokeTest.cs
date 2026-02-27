using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using NUnit.Framework;

namespace Tests;

[TestFixture]
public class SnippetSmokeTest : EgmTestBase
{
    private IUtpCommandService utpCommandService;
    private SaeFacade saeFacade;
    private SnippetController snippetController;

    [SetUp]
    public void SetUp()
    {
        utpCommandService = new UtpCommandService(Utp); // Utp comes from EgmTestBase
        saeFacade = new SaeFacade(utpCommandService);
        snippetController = new SnippetController(saeFacade);
    }

    [Test]
    public async Task PlayOneSnippet_GameStartsAndEnds()
    {
        // 1. Path to your snippet XML file
        var snippetFile = @"C:\Path\To\YourSnippet.xml"; // <-- Change this to your actual file

        // 2. Load the snippet XML
        var xml = XDocument.Load(snippetFile);
        var ns = xml.Root.GetDefaultNamespace();
        var snippetElement = xml.Descendants(ns + "Snippet").FirstOrDefault() ?? xml.Root;

        // 3. Set denomination if present
        var betSituation = snippetElement.Descendants(ns + "BetSituation").FirstOrDefault();
        if (betSituation != null)
        {
            var denomCents = int.Parse(betSituation.Attribute("denomcents")?.Value ?? "100");
            Egm.Api.SetGameDenoms(0, new[] { denomCents });
        }

        // 4. Upload, activate, and start the snippet
        await snippetController.UploadActivateAndStartSnippetAsync(snippetFile, cancellationToken: CancellationToken);

        // 5. Listen for game start/end
        bool started = false, ended = false;
        void OnGameStart(object? sender, EventArgs e) => started = true;
        void OnGameEnd(object? sender, EventArgs e) => ended = true;

        try
        {
            Egm.Api.GameStart += OnGameStart;
            Egm.Api.GameEnd += OnGameEnd;

            Egm.AddCreditsAndBypassStartingChooser();
            await Task.Delay(1000);

            Egm.Api.PressButton(7); // Spin

            // Wait for game to start
            int timeoutMs = 10000, waited = 0;
            while (!started && waited < timeoutMs)
            {
                await Task.Delay(100);
                waited += 100;
            }
            Assert.That(started, Is.True, "Game did not start!");

            // Wait for game to end
            waited = 0;
            while (!ended && waited < timeoutMs)
            {
                await Task.Delay(100);
                waited += 100;
            }
            Assert.That(ended, Is.True, "Game did not end!");

            // Wait for idle state
            while (Egm.Api.GetState() != EgmClientsLite.Interfaces.Enumerations.GameState.Idle)
                await Task.Delay(100);

            Console.WriteLine("Snippet played: Game started and ended successfully.");
        }
        finally
        {
            Egm.Api.GameStart -= OnGameStart;
            Egm.Api.GameEnd -= OnGameEnd;
        }
    }
}