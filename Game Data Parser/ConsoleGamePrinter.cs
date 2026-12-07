namespace Game_Data_Parser;

public class ConsoleGamePrinter : IGamePrinter
{
    public void Print(string fileName, List<Game> games)
    {
        Console.WriteLine($"Current games present in file {fileName}:\n");

        foreach (Game game in games)
        {
            Console.WriteLine(
                $"{game.Title}; released in {game.ReleaseYear}; rating: {game.Rating}"
            );
        }
    }
}