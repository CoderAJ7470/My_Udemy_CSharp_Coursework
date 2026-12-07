namespace Game_Data_Parser;

public interface IConsoleMessagePrinter
{
    void PrintInvalidFileNameMessage();

    void PrintFileNotFoundMessage();

    void PrintFileIsEmptyMessage();

    void PrintInvalidJsonMessages(string fileName, string json);

    void PrintPressAnyKeyToExitMessage();

    void PrintPressAnyKeyToCloseMessage();
}