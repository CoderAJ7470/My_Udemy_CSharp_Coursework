namespace Game_Data_Parser;

public class ConsoleFileNameProvider : IFileNameProvider
{
    public string? GetFileName()
    {
        Console.Write("\nEnter the JSON file name, or type 'e' to exit: ");
        return Console.ReadLine();
    }
}