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
    public class SnippetAutoplaySmokeTest : EgmTestBase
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
        public async Task PlayAllSnippetsInFolder_Smoke()
        {
            string snippetsFolder = @"C:\Development\Games\Game-009LAP\Paytables\Snippets\Show"; // <-- Set your actual path here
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
                    int denomCents = int.Parse(betSituation.Attribute("denomcents")?.Value ?? "100");
                    Egm.Api.SetGameDenoms(0, new[] { denomCents });
                }

                // Upload, activate, and start the snippet
                await snippetController.UploadActivateAndStartSnippetAsync(snippetFile, cancellationToken: CancellationToken);

                // Play the game and check start/end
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
                    Assert.That(started, Is.True, $"Game did not start for {snippetFile}");

                    // Wait for game to end
                    waited = 0;
                    while (!ended && waited < timeoutMs)
                    {
                        await Task.Delay(100);
                        waited += 100;
                    }
                    
                    Assert.That(ended, Is.True, $"Game did not end for {snippetFile}");

                    // Wait for idle state
                    while (Egm.Api.GetState() != GameState.Idle)
                        await Task.Delay(100);

                    Console.WriteLine($"Snippet {Path.GetFileName(snippetFile)}: Game started and ended successfully.");
                }
                finally
                {
                    Egm.Api.GameStart -= OnGameStart;
                    Egm.Api.GameEnd -= OnGameEnd;
                }
            }

            Console.WriteLine("All snippets played (smoke test).");
        }
    }
}