using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using NUnit.Framework;
using EgmClientsLite.Interfaces.Enumerations;

namespace Tests
{
    [TestFixture]
    public class SnippetAutoplayTests : EgmTestBase
    {
        private IUtpCommandService utpCommandService;
        private SaeFacade saeFacade;
        private SnippetController snippetController;

        [SetUp]
        public void SetUp()
        {
            utpCommandService = new UtpCommandService(Utp); // Utp is ResilientUtpClient from base
            saeFacade = new SaeFacade(utpCommandService);
            snippetController = new SnippetController(saeFacade);
        }

        [Test]
        public async Task PlayAllSnippetsInFolder_Autoplay()
        {
            var snippetsFolder = @"C:\Users\ddg71749\OneDrive - IGT\Desktop\standalone FVS\GameOfTheGodsZeus.Standalone.1.0.0-ci-20260114-0119-256\package\Paytables\Snippets\Show"; // <-- Set your actual path here
            var snippetFiles = Directory.GetFiles(snippetsFolder, "*.xml");

            foreach (var snippetFile in snippetFiles)
            {
                Console.WriteLine($"Processing snippet: {Path.GetFileName(snippetFile)}");

                // Load snippet XML
                var xml = XDocument.Load(snippetFile);
                var ns = xml.Root.GetDefaultNamespace();
                var snippetElement = xml.Descendants(ns + "Snippet").FirstOrDefault() ?? xml.Root;

                // Set up denomination if BetSituation is present
                var betSituation = snippetElement.Descendants(ns + "BetSituation").FirstOrDefault();
                if (betSituation != null)
                {
                    var denomCents = int.Parse(betSituation.Attribute("denomcents")?.Value ?? "100");
                    Egm.Api.SetGameDenoms(0, new[] { denomCents });
                }

                // Upload, activate, and start the snippet
                await snippetController.UploadActivateAndStartSnippetAsync(snippetFile, cancellationToken: CancellationToken);

                // Play the game and wait for it to finish
                await PlayOneGame();

                // Check win amount against totalWin attribute
                var totalWinAttr = snippetElement.Attribute("totalWin");
                if (totalWinAttr != null)
                {
                    var expectedWin = int.Parse(totalWinAttr.Value);
                    var actualWin = Egm.GetWinAmount();
                    Console.WriteLine($"Expected win: {expectedWin}, Actual win: {actualWin}");
                    Assert.That(actualWin, Is.EqualTo((long)expectedWin), $"Win mismatch for {snippetFile}");
                }
            }

            Console.WriteLine("All snippets played.");
        }

        // Use your existing PlayOneGame method from your test base
        public async Task PlayOneGame()
        {
            var gameEnded = false;
            var gameStarted = false;

            void ApiOnGameEnd(object? sender, EventArgs e) => gameEnded = true;
            void ApiOnGameStart(object? sender, EventArgs e) => gameStarted = true;

            try
            {
                Egm.Api.GameStart += ApiOnGameStart;
                Egm.Api.GameEnd += ApiOnGameEnd;

                Egm.AddCreditsAndBypassStartingChooser();
                await Task.Delay(1000);

                Egm.Api.PressButton(7); // Spin

                while (!gameStarted) await Task.Delay(100);
                Egm.Api.GameStart -= ApiOnGameStart;

                while (!gameEnded) await Task.Delay(100);

                while (Egm.Api.GetState() != GameState.Idle) await Task.Delay(100);
            }
            finally
            {
                Egm.Api.GameEnd -= ApiOnGameEnd;
                Egm.Api.GameStart -= ApiOnGameStart;
            }
        }
    }
}