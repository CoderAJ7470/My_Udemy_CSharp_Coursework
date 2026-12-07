namespace Game_Data_Parser;

public class FileErrorLogger : IErrorLogger
{
    private readonly string _logFileName = "errors.txt";

    public void Log(string message)
    {
        File.AppendAllText(
            _logFileName,
            $"{DateTime.Now}: {message}{Environment.NewLine}"
        );
    }
}