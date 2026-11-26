using System.Text.Json;

namespace CookieRecipeCreator
{
    public class JsonRecipeRepository : IRecipeRepository
    {
        private readonly string _filePath = "cookie_recipes.json";

        public List<Recipe> GetRecipes(List<Ingredient> availableIngredients)
        {
            var recipes = new List<Recipe>();

            if (!File.Exists(_filePath))
            {
                return recipes;
            }

            string json = File.ReadAllText(_filePath);
            List<string>? recipeLines = JsonSerializer.Deserialize<List<string>>(json);

            if (recipeLines is null)
            {
                return recipes;
            }

            foreach (string recipeLine in recipeLines)
            {
                Recipe recipe = CreateRecipeFromLine(recipeLine, availableIngredients);

                if (recipe.Ingredients.Count > 0)
                {
                    recipes.Add(recipe);
                }
            }

            return recipes;
        }

        public void SaveRecipe(Recipe recipe)
        {
            var recipeLines = new List<string>();

            if (File.Exists(_filePath))
            {
                string existingJson = File.ReadAllText(_filePath);
                List<string>? existingLines =
                    JsonSerializer.Deserialize<List<string>>(existingJson);

                if (existingLines is not null)
                {
                    recipeLines = existingLines;
                }
            }

            var ingredientIds = new List<string>();

            foreach (Ingredient ingredient in recipe.Ingredients)
            {
                ingredientIds.Add(ingredient.Id.ToString());
            }

            recipeLines.Add(string.Join(", ", ingredientIds));

            string json = JsonSerializer.Serialize(recipeLines);
            File.WriteAllText(_filePath, json);
        }

        private Recipe CreateRecipeFromLine(
            string recipeLine,
            List<Ingredient> availableIngredients)
        {
            var recipe = new Recipe();
            string[] ingredientIds = recipeLine.Split(',');

            foreach (string ingredientIdText in ingredientIds)
            {
                if (int.TryParse(ingredientIdText.Trim(), out int ingredientId))
                {
                    foreach (Ingredient ingredient in availableIngredients)
                    {
                        if (ingredient.Id == ingredientId)
                        {
                            recipe.Ingredients.Add(ingredient);
                            break;
                        }
                    }
                }
            }

            return recipe;
        }
    }
}