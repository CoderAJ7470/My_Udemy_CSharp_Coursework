using System.Text.Json;

namespace Game_Data_Parser;

public class GameParser : IGameParser
{
    public List<Game> Parse(string json)
    {
        List<Game>? games = JsonSerializer.Deserialize<List<Game>>(json);

        return games;
    }
}