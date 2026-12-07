namespace Game_Data_Parser;

public class GameFileReader : IGameFileReader
{
    public string ReadFile(string fileName)
    {
        return File.ReadAllText(fileName);
    }
}