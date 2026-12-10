namespace MyRecipes.Models
{
    public partial class Ingredient
    {
        // цена одной единицы (1 г, 1 мл или 1 шт.)
        public double Price
        {
            get
            {
                return (double)Cost / CostForCount;
            }
        }
    }
}
