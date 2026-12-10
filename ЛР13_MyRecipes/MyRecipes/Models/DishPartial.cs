using System.Linq;

namespace MyRecipes.Models
{
    public partial class Dish
    {
        // стоимость всех ингредиентов рецепта, делённая на количество порций
        public double ServingPrice
        {
            get
            {
                var allIngredient = CookingStage.SelectMany(x => x.IngredientOfStage).ToList();
                double TotalSum = allIngredient.Sum(x => x.Quantity * x.Ingredient.Price);
                double price = TotalSum / ServingQuantity;
                return price;
            }
        }
    }
}
