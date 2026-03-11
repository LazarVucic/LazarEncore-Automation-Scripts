namespace Tests;

using BugSweeper.Tests;
using EgmClientsLite.Interfaces.Enumerations;

[TestFixture]
public class Tests : EgmTestBase
{
    #region Methods
    [Test]
    public async Task DumpStatusDatabase()
    {
        var connected = await Utp.Connect(CancellationToken);
        Assert.That(connected, Is.True);

        var statusDb = new StatusDatabaseFacade(new UtpCommandService(Utp));
        var dump = await statusDb.DumpStatusDatabaseAsync();

        var outputPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "StatusDatabaseDump.json");

        await File.WriteAllTextAsync(outputPath, dump.ToJsonString());
        Console.WriteLine($"[DUMP] StatusDatabase written to: {outputPath}");
        Console.WriteLine($"[DUMP] Total characters: {dump.ToJsonString().Length}");
    }
    [Test]
    public void AddCredits()
    {
        var startingCredits = Egm.Api.Proxy.GetCurrentCredits();
        Egm.AddCredits(1000);
        Assert.That(
            Egm.Api.Proxy.GetCurrentCredits(),
            Is.EqualTo(startingCredits + 1000));
    }

    [Test]
    public async Task GetUtpModulesAndCommands()
    {
        var connected = await Utp.Connect(CancellationToken);
        Assert.That(connected, Is.True);

        // Get modules and their commands using Utp.GetClientModules
        var modules = await Utp.GetClientModules(CancellationToken);
        Assert.That(modules, Is.Not.Null.Or.Empty);
        Console.WriteLine("UTP Modules:");
        foreach (var module in modules)
        {
            Console.WriteLine($"- {module.Name} (Enabled: {module.Enabled}, Version: {module.ModuleVersion})");
            if (module.Commands != null && module.Commands.Count > 0)
            {
                Console.WriteLine($"  Commands:");
                foreach (var command in module.Commands)
                {
                    Console.WriteLine($"    - {command.Command}");
                    if (!string.IsNullOrEmpty(command.Description))
                        Console.WriteLine($"      Description: {command.Description}");
                    if (command.Parameters != null && command.Parameters.Count > 0)
                    {
                        Console.WriteLine($"      Parameters:");
                        foreach (var param in command.Parameters)
                        {
                            Console.WriteLine($"        - {param.Name} ({param.Type}): {param.Description}");
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    ///     Repeatedly plays a game until a win is achieved.
    /// </summary>
    [Test]
    public async Task PlayGameUntilWin()
    {
        do
        {
            // If no win was achieved, we need to play another game.
            await PlayOneGame();
        }
        while(Egm.GetWinAmount() == 0);
    }
    
    /// <summary>
    ///     Plays a single game.
    /// </summary>
    public async Task PlayOneGame()
    {
        var gameEnded = false;
        var gameStarted = false;

        void ApiOnGameEnd(
            object? sender,
            EventArgs e)
        {
            gameEnded = true;
        }

        void ApiOnGameStart(
            object? sender,
            EventArgs e)
        {
            gameStarted = true;
        }

        try
        {
            Egm.Api.GameStart += ApiOnGameStart;
            Egm.Api.GameEnd += ApiOnGameEnd;

            // Add credits to the machine.
            Egm.AddCreditsAndBypassStartingChooser();
            await Task.Delay(1000);

            // Press the Bet Up button to set the bet.
            // This can be removed if the desired bet is already set.
            Egm.Api.PressButton(10);
            await Task.Delay(300);

            // Press the Spin button to start the game.
            Egm.Api.PressButton(7);
            while(!gameStarted)
            {
                await Task.Delay(100);
            }

            Egm.Api.GameStart -= ApiOnGameStart;

            // This example assumes that the game will play itself until a win is achieved:
            // If the game requires any player decisions (i.e. Pick Bonuses), that will need to be implemented here

            // Wait until the game has ended. 
            while(!gameEnded)
            {
                await Task.Delay(100);
            }

            // Need to wait for rollup to complete and Game State to return to Idle.
            while(Egm.Api.GetState() != GameState.Idle)
            {
                await Task.Delay(100);
            }
        }
        finally
        {
            Egm.Api.GameEnd -= ApiOnGameEnd;
            Egm.Api.GameStart -= ApiOnGameStart;
        }
    }

    /// <summary>
    ///     Cashes out and clears a handpay tilt.
    /// </summary>
    [Test]
    public async Task CashoutAndClearHandpay()
    {
        var handpayPending = false;
        var handpayCleared = false;

        Egm.Api.HandpayPending += (sender, args) =>
        {
            handpayPending = true;
        };
        Egm.Api.HandpayCleared += (sender, args) =>
        {
            handpayCleared = true;
        };

        Egm.Api.CashOut();

        if(handpayPending)
        {
            await Task.Delay(5000);
            Egm.Api.DeactivateSwitch(SwitchType.Handpay);
            Egm.Api.CycleSwitch(SwitchType.Handpay);
        }

        Assert.That(handpayCleared, Is.True, "Handpay was not successfully cleared.");
    }

    #endregion
}
