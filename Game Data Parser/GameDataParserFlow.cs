using System.Text.Json;

namespace Game_Data_Parser;

public class GameDataParserFlow
{
    private readonly IFileNameProvider _fileNameProvider;
    private readonly IGameFileReader _fileReader;
    private readonly IGameParser _gameParser;
    private readonly IGamePrinter _gamePrinter;
    private readonly IErrorLogger _errorLogger;
    private readonly IConsoleMessagePrinter _consoleMessagePrinter;

    public GameDataParserFlow(
        IFileNameProvider fileNameProvider,
        IGameFileReader fileReader,
        IGameParser gameParser,
        IGamePrinter gamePrinter,
        IErrorLogger errorLogger,
        IConsoleMessagePrinter consoleMessagePrinter
        )
    {
        _fileNameProvider = fileNameProvider;
        _fileReader = fileReader;
        _gameParser = gameParser;
        _gamePrinter = gamePrinter;
        _errorLogger = errorLogger;
        _consoleMessagePrinter = consoleMessagePrinter;
    }

    public void Run()
    {
        while (true)
        {
            string json;
            string? fileName = _fileNameProvider.GetFileName();

            if (fileName == "e" || fileName == "E")
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                _consoleMessagePrinter.PrintInvalidFileNameMessage();
                continue;
            }

            if (!File.Exists(fileName))
            {
                _consoleMessagePrinter.PrintFileNotFoundMessage();
                continue;
            }

            try
            {
                json = _fileReader.ReadFile(fileName);
            }
            catch (IOException exception)
            {
                _errorLogger.Log(exception.ToString());

                _consoleMessagePrinter.PrintFileNotFoundMessage();

                continue;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                _consoleMessagePrinter.PrintFileIsEmptyMessage();
                _consoleMessagePrinter.PrintPressAnyKeyToExitMessage();
                Console.ReadKey(true);
                return;
            }

            try
            {
                List<Game> games = _gameParser.Parse(json);

                _gamePrinter.Print(fileName, games);

                _consoleMessagePrinter.PrintPressAnyKeyToExitMessage();
                Console.ReadKey(true);

                return;
            }
            catch (JsonException exception)
            {
                _errorLogger.Log(exception.ToString());

                _consoleMessagePrinter.PrintInvalidJsonMessages(fileName, json);
                _consoleMessagePrinter.PrintPressAnyKeyToCloseMessage();
                Console.ReadKey(true);

                return;
            }
        }
    }
}