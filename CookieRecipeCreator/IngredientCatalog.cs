namespace CookieRecipeCreator
{
    public class IngredientCatalog
    {
        public List<Ingredient> Ingredients { get; } =
        [
            new Ingredient(1, "Wheat flour", "Sieve, then add to other ingredients."),
            new Ingredient(2, "Coconut flour", "Sieve, then add to other ingredients."),
            new Ingredient(3, "Butter", "Melt on low heat, add to other ingredients."),
            new Ingredient(4, "Chocolate chips", "Melt on low heat, then add to other ingredients."),
            new Ingredient(5, "Sugar", "Add to other ingredients."),
            new Ingredient(6, "Cardamom", "Add to other ingredients."),
            new Ingredient(7, "Cinnamon", "Add to other ingredients."),
            new Ingredient(8, "Cocoa powder", "Sieve, then add to other ingredients.")
        ];
    }
}
