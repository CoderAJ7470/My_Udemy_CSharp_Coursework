using CookieRecipeCreator;

var ingredientCatalog = new IngredientCatalog();
var ingredients = ingredientCatalog.Ingredients;
string? userInput;
bool validIngredient;

Console.WriteLine("Create your own cookie recipe! Choose from the following ingredients: \n");

foreach (var ingredient in ingredients)
{
    Console.WriteLine($"{ingredient.Id}. {ingredient.Name}");
}

do
{
    Console.WriteLine("Add an ingredient by its number or enter any other key to print your recipe:");
    userInput = Console.ReadLine();

    bool isSuccessful = int.TryParse(userInput, out int userChoice);

    validIngredient = false;

    if (isSuccessful)
    {
        foreach (var ingredient in ingredients)
        {
            if (userChoice == ingredient.Id)
            {
                validIngredient = true;
                break;
            }
        }
    }
} while (validIngredient);

Console.ReadKey();
