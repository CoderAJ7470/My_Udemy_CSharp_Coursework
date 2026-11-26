namespace CookieRecipeCreator
{
    public class TextRecipeRepository : IRecipeRepository
    {
        private readonly string _filePath = "cookie_recipes.txt";

        public List<Recipe> GetRecipes(List<Ingredient> availableIngredients)
        {
            var recipes = new List<Recipe>();

            if (!File.Exists(_filePath))
            {
                return recipes;
            }

            string[] recipeLines = File.ReadAllLines(_filePath);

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
            var ingredientIds = new List<string>();

            foreach (Ingredient ingredient in recipe.Ingredients)
            {
                ingredientIds.Add(ingredient.Id.ToString());
            }

            string recipeLine = string.Join(", ", ingredientIds);

            File.AppendAllText(_filePath, recipeLine + Environment.NewLine);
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