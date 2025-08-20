using System;

// Interface
interface IGameEngine
{
    void Play();
}

// Spil 1
class GuessNumberGame : IGameEngine
{
    public void Play()
    {
        Console.WriteLine("Playing Guess the Number Game!");
        // Her kunne man implementere spil-logik
    }
}

// Spil 2
class RockPaperScissorsGame : IGameEngine
{
    public void Play()
    {
        Console.WriteLine("Playing Rock Paper Scissors Game!");
        // Her kunne man implementere spil-logik
    }
}

// GameRunner med DI
class GameRunner
{
    private readonly IGameEngine _game;

    public GameRunner(IGameEngine game)
    {
        _game = game;
    }

    public void Run()
    {
        _game.Play();
    }
}

// Test program med simpel "DI-container"
class Program
{
    static void Main()
    {
        string chosenGame = "RockPaperScissors";

        
        IGameEngine game = chosenGame switch
        {
            "GuessNumber" => new GuessNumberGame(),
            "RockPaperScissors" => new RockPaperScissorsGame(),
            _ => throw new Exception("Unknown game")
        };

        GameRunner runner = new GameRunner(game);
        runner.Run();
    }
}
