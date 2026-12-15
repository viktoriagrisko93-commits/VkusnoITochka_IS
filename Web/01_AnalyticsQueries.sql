-- ============================================================================
-- Проект: ИС сети ресторанов «Вкусно — и точка» (VkusnoITochka_IS)
-- Версия: 1.26.12.15 | Кафедра ТИМ УрФУ
-- Роль №5: Разработчик аналитики (модуль Web-отчётности)
-- Описание: Копия 4 аналитических представлений (VIEW) для папки Web/
-- ============================================================================

USE [VkusnoITochkaDB];
GO

SELECT * FROM dbo.vw_SalesAnalytics ORDER BY SaleDate DESC, TotalRevenue DESC;
SELECT * FROM dbo.vw_MenuPopularityAndMargin ORDER BY PortionsSold DESC;
SELECT * FROM dbo.vw_CriticalStockAlerts ORDER BY StockRatio ASC;
SELECT * FROM dbo.vw_IngredientMovementSummary ORDER BY RestaurantID, IngredientName;
GO
