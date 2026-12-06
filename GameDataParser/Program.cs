string userInput = "";

do
{
    Console.WriteLine("\nHello user! Please enter the name of the file you want to read:");

    userInput = Console.ReadLine();

    // send user input to method that processes user input
    // readFile -> reads contents of tghe file and returns the json

    if (string.IsNullOrEmpty(userInput))
    {
        Console.WriteLine("\nString cannot be null or empty.");

        continue;
    }
} while (!string.IsNullOrEmpty(userInput));

Console.ReadKey();
