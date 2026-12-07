namespace Game_Data_Parser;

public class ConsoleMessagePrinter : IConsoleMessagePrinter
{
    public void PrintInvalidFileNameMessage()
    {
        Console.WriteLine("\nPlease enter a valid JSON file name.");
    }

    public void PrintFileNotFoundMessage()
    {
        Console.WriteLine(
            "\nFile not found or does not exist. Please check the file name and try again."
        );
    }

    public void PrintFileIsEmptyMessage()
    {
        Console.WriteLine("\nThe file you opened is blank.");
    }

    public void PrintInvalidJsonMessages(string fileName, string json)
    {
        Console.WriteLine(
            "\nSorry but the file has invalid JSON that prevents opening it."
        );

        Console.WriteLine(
            $"\nThe JSON in {fileName} was found to be in an invalid format. Showing the JSON body below:"
        );

        Console.WriteLine(json);
    }

    public void PrintPressAnyKeyToExitMessage()
    {
        Console.WriteLine("\nPress any key to exit.");
    }

    public void PrintPressAnyKeyToCloseMessage()
    {
        Console.WriteLine("\nPress any key to close.");
    }
}