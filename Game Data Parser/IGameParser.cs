namespace Game_Data_Parser;

public interface IGameParser
{
    List<Game> Parse(string json);
}