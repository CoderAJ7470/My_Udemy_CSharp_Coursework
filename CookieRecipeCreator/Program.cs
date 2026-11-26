using CookieRecipeCreator;

var ingredientCatalog = new IngredientCatalog();
var ingredients = ingredientCatalog.Ingredients;
var recipe = new Recipe();

FileType fileType = FileType.Json;

IRecipeRepository recipeRepository;

if (fileType == FileType.Txt)
{
    recipeRepository = new TextRecipeRepository();
}
else
{
    recipeRepository = new JsonRecipeRepository();
}

List<Recipe> savedRecipes = recipeRepository.GetRecipes(ingredients);

if (savedRecipes.Count > 0)
{
    Console.WriteLine("Existing recipes:");

    for (int i = 0; i < savedRecipes.Count; i++)
    {
        Console.WriteLine($"\n{i + 1}.");

        foreach (Ingredient ingredient in savedRecipes[i].Ingredients)
        {
            Console.WriteLine(
                $"{ingredient.Name}. {ingredient.PreparationInstruction}"
            );
        }
    }

    Console.WriteLine();
}

Console.WriteLine("Create your own cookie recipe! Choose from the following ingredients:\n");

foreach (var ingredient in ingredients)
{
    Console.WriteLine($"{ingredient.Id}. {ingredient.Name}");
}

while (true)
{
    Console.WriteLine(
        "\nAdd another ingredient by its ID, or type anything else when finished."
    );
    Console.Write("Ingredient ID: ");

    string? userInput = Console.ReadLine();

    if (!int.TryParse(userInput, out int userChoice))
    {
        break;
    }

    Ingredient? selectedIngredient = null;

    foreach (var ingredient in ingredients)
    {
        if (ingredient.Id == userChoice)
        {
            selectedIngredient = ingredient;
            break;
        }
    }

    if (selectedIngredient is null)
    {
        Console.WriteLine("That ID is not in the ingredient list. Try again.");
        continue;
    }

    recipe.Ingredients.Add(selectedIngredient);
    Console.WriteLine($"{selectedIngredient.Id}.");
}

if (recipe.Ingredients.Count == 0)
{
    Console.WriteLine("No ingredients have been selected. Recipe will not be saved.");
}
else
{
    Console.WriteLine("\nRecipe added:");

    foreach (var ingredient in recipe.Ingredients)
    {
        Console.WriteLine(
            $"{ingredient.Name}. {ingredient.PreparationInstruction}"
        );
    }

    recipeRepository.SaveRecipe(recipe);
}

Console.WriteLine("\nPress any key to close this program.");
Console.ReadKey(true);