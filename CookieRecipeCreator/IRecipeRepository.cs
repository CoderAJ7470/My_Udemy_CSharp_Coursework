namespace CookieRecipeCreator
{
    public interface IRecipeRepository
    {
        List<Recipe> GetRecipes(List<Ingredient> availableIngredients);

        void SaveRecipe(Recipe recipe);
    }
}