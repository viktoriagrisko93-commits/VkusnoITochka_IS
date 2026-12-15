-- ============================================================================
-- Проект: ИС сети ресторанов «Вкусно — и точка» (VkusnoITochka_IS)
-- Версия: 1.26.12.15 | Кафедра ТИМ УрФУ
-- Роль №5: Разработчик аналитики
-- Описание: 4 обязательных аналитических представления (VIEW) для веб-модуля
-- ============================================================================

USE [VkusnoITochkaDB];
GO

-- 1. Выручка, число заказов и средний чек в разрезе дат, ресторанов, каналов и оплаты
CREATE OR ALTER VIEW dbo.vw_SalesAnalytics
AS
SELECT
    CAST(o.OrderDateTime AS DATE) AS SaleDate,
    r.RestaurantID,
    r.[Name]                      AS RestaurantName,
    r.City,
    o.OrderChannel,
    o.PaymentMethod,
    COUNT(o.OrderID)              AS OrdersCount,
    SUM(o.TotalAmount)            AS TotalRevenue,
    CAST(AVG(o.TotalAmount) AS NUMERIC(12, 2)) AS AvgCheck
FROM dbo.Orders o
INNER JOIN dbo.Restaurants r ON r.RestaurantID = o.RestaurantID
WHERE o.[Status] <> N'Отменён'
GROUP BY
    CAST(o.OrderDateTime AS DATE),
    r.RestaurantID,
    r.[Name],
    r.City,
    o.OrderChannel,
    o.PaymentMethod;
GO

-- 2. Популярность блюд, расчётная себестоимость сырья по техкартам, маржа и Food Cost %
CREATE OR ALTER VIEW dbo.vw_MenuPopularityAndMargin
AS
WITH DishCost AS (
    SELECT
        rec.MenuItemID,
        SUM(rec.QuantityPerPortion * ing.UnitCost) AS PortionIngredientCost
    FROM dbo.Recipes rec
    INNER JOIN dbo.Ingredients ing ON ing.IngredientID = rec.IngredientID
    GROUP BY rec.MenuItemID
)
SELECT
    mi.MenuItemID,
    mc.CategoryName,
    mi.ItemName,
    mi.Price,
    ISNULL(dc.PortionIngredientCost, 0)                                     AS PortionCost,
    ISNULL(SUM(oi.Quantity), 0)                                             AS PortionsSold,
    ISNULL(SUM(oi.LineTotal), 0)                                            AS Revenue,
    ISNULL(SUM(oi.Quantity * ISNULL(dc.PortionIngredientCost, 0)), 0)       AS TotalIngredientCost,
    ISNULL(SUM(oi.LineTotal), 0) - ISNULL(SUM(oi.Quantity * ISNULL(dc.PortionIngredientCost, 0)), 0) AS GrossMargin,
    CASE
        WHEN ISNULL(SUM(oi.LineTotal), 0) > 0
            THEN CAST((ISNULL(SUM(oi.Quantity * ISNULL(dc.PortionIngredientCost, 0)), 0) * 100.0) / SUM(oi.LineTotal) AS NUMERIC(6, 2))
        ELSE CAST(0 AS NUMERIC(6, 2))
    END AS FoodCostPercent
FROM dbo.MenuItems mi
INNER JOIN dbo.MenuCategories mc ON mc.CategoryID = mi.CategoryID
LEFT JOIN DishCost dc ON dc.MenuItemID = mi.MenuItemID
LEFT JOIN dbo.OrderItems oi ON oi.MenuItemID = mi.MenuItemID
LEFT JOIN dbo.Orders o ON o.OrderID = oi.OrderID AND o.[Status] <> N'Отменён'
WHERE oi.OrderItemID IS NULL OR o.OrderID IS NOT NULL
GROUP BY
    mi.MenuItemID,
    mc.CategoryName,
    mi.ItemName,
    mi.Price,
    dc.PortionIngredientCost;
GO

-- 3. Мониторинг критических остатков сырья на складах ресторанов
CREATE OR ALTER VIEW dbo.vw_CriticalStockAlerts
AS
SELECT
    rs.StockID,
    r.RestaurantID,
    r.[Name]         AS RestaurantName,
    r.City,
    i.IngredientID,
    i.IngredientName,
    i.Unit,
    rs.CurrentQuantity,
    i.MinStockLevel,
    CASE
        WHEN i.MinStockLevel > 0 THEN CAST(rs.CurrentQuantity / i.MinStockLevel AS NUMERIC(10, 2))
        ELSE CAST(999.00 AS NUMERIC(10, 2))
    END AS StockRatio,
    CASE
        WHEN rs.CurrentQuantity <= i.MinStockLevel       THEN N'Критично'
        WHEN rs.CurrentQuantity <= i.MinStockLevel * 1.5 THEN N'Низкий запас'
        ELSE N'Норма'
    END AS StockStatus,
    rs.UpdatedAt
FROM dbo.RestaurantStock rs
INNER JOIN dbo.Restaurants r ON r.RestaurantID = rs.RestaurantID
INNER JOIN dbo.Ingredients i ON i.IngredientID = rs.IngredientID;
GO

-- 4. Сводный баланс движения сырья (поставки, расход по заказам, списание брака)
CREATE OR ALTER VIEW dbo.vw_IngredientMovementSummary
AS
SELECT
    r.RestaurantID,
    r.[Name] AS RestaurantName,
    i.IngredientID,
    i.IngredientName,
    i.Unit,
    i.UnitCost,
    SUM(CASE WHEN sm.MovementType = N'Поставка'         THEN sm.Quantity ELSE 0 END) AS SuppliedQty,
    SUM(CASE WHEN sm.MovementType = N'Расход по заказу' THEN sm.Quantity ELSE 0 END) AS OrderUsedQty,
    SUM(CASE WHEN sm.MovementType = N'Списание'         THEN sm.Quantity ELSE 0 END) AS WriteOffQty,
    CAST(SUM(CASE WHEN sm.MovementType = N'Поставка'         THEN sm.Quantity * i.UnitCost ELSE 0 END) AS NUMERIC(12, 2)) AS SuppliedCost,
    CAST(SUM(CASE WHEN sm.MovementType = N'Расход по заказу' THEN sm.Quantity * i.UnitCost ELSE 0 END) AS NUMERIC(12, 2)) AS OrderUsedCost,
    CAST(SUM(CASE WHEN sm.MovementType = N'Списание'         THEN sm.Quantity * i.UnitCost ELSE 0 END) AS NUMERIC(12, 2)) AS WriteOffCost
FROM dbo.StockMovements sm
INNER JOIN dbo.Restaurants r ON r.RestaurantID = sm.RestaurantID
INNER JOIN dbo.Ingredients i ON i.IngredientID = sm.IngredientID
GROUP BY
    r.RestaurantID,
    r.[Name],
    i.IngredientID,
    i.IngredientName,
    i.Unit,
    i.UnitCost;
GO
