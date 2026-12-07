namespace Game_Data_Parser;

// Represents data for a game in the JSON file
public class Game
{
    // Property for getting and setting the game title of each game in the JSON
    public string Title { get; set; } = "";

    // Property for getting/setting the release year of each game in the JSON
    public int ReleaseYear { get; set; }

    // Property for getting/setting the rating for each game in the JSON
    public double Rating { get; set; }
}