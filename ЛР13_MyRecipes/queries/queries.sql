-- 1. Стоимость запасов в холодильнике
SELECT CAST(SUM(AvailableCount * Cost / CostForCount) AS DECIMAL(12,2)) AS StockValue
FROM Ingredient;
GO
-- 2. Цена порции каждого блюда
SELECT d.Name,
       CAST(ISNULL(SUM(x.Quantity * i.Cost / i.CostForCount), 0) / d.ServingQuantity AS DECIMAL(10,2)) AS PortionPrice
FROM Dish d
LEFT JOIN CookingStage s ON s.DishId = d.Id
LEFT JOIN IngredientOfStage x ON x.CookingStageId = s.Id
LEFT JOIN Ingredient i ON i.Id = x.IngredientId
GROUP BY d.Id, d.Name, d.ServingQuantity
ORDER BY d.Id;
GO
-- 3. Блюда, в которые входит заданный ингредиент
DECLARE @name NVARCHAR(50) = N'Сыр твердый';
SELECT DISTINCT d.Name
FROM Dish d
JOIN CookingStage s ON s.DishId = d.Id
JOIN IngredientOfStage x ON x.CookingStageId = s.Id
JOIN Ingredient i ON i.Id = x.IngredientId
WHERE i.Name = @name
ORDER BY d.Name;