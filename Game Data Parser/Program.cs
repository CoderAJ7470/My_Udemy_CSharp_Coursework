using Game_Data_Parser;

var gameDataParserFlow = new GameDataParserFlow(
    new ConsoleFileNameProvider(),
    new GameFileReader(),
    new GameParser(),
    new ConsoleGamePrinter(),
    new FileErrorLogger(),
    new ConsoleMessagePrinter()
);

gameDataParserFlow.Run();