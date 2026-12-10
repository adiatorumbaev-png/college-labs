using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyRecipes.Models;

namespace MyRecipes.Tests
{
    [TestClass]
    public class CalculationTests
    {
        private static Ingredient Item(decimal cost, double costForCount)
        {
            return new Ingredient { Cost = cost, CostForCount = costForCount };
        }

        private static Dish MakeDish(int servings, params IngredientOfStage[] parts)
        {
            var stage = new CookingStage();
            foreach (var part in parts)
                stage.IngredientOfStage.Add(part);
            var dish = new Dish { ServingQuantity = servings };
            dish.CookingStage.Add(stage);
            return dish;
        }

        private static IngredientOfStage Part(double quantity, decimal cost, double costForCount)
        {
            return new IngredientOfStage { Quantity = quantity, Ingredient = Item(cost, costForCount) };
        }

        [TestMethod]
        public void Price_DividesCostByCount()
        {
            Assert.AreEqual(0.75, Item(150, 200).Price, 0.000001);
        }

        [TestMethod]
        public void Price_NotIntegerDivision()
        {
            Assert.AreEqual(0.1, Item(100, 1000).Price, 0.000001);
        }

        [TestMethod]
        public void StockValue_IsPriceByAvailableCount()
        {
            var cheese = Item(150, 200);
            cheese.AvailableCount = 200;
            Assert.AreEqual(150, cheese.Price * cheese.AvailableCount, 0.000001);
        }

        [TestMethod]
        public void ServingPrice_SumsPartsAndDividesByServings()
        {
            var dish = MakeDish(4, Part(300, 150, 200), Part(1, 60, 10), Part(30, 100, 1000), Part(70, 200, 900));
            Assert.AreEqual(62.39, Math.Round(dish.ServingPrice, 2), 0.000001);
        }

        [TestMethod]
        public void ServingPrice_DishWithoutIngredients_IsZero()
        {
            Assert.AreEqual(0, MakeDish(2).ServingPrice, 0.000001);
        }

        [TestMethod]
        public void ServingPrice_RoundsToTwoDigits()
        {
            var dish = MakeDish(3, Part(1, 10, 1));
            Assert.AreEqual("3.33", dish.ServingPrice.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
