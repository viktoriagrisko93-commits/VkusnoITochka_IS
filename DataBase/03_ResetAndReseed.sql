-- ============================================================================
-- Проект: ИС сети ресторанов «Вкусно — и точка» (VkusnoITochka_IS)
-- Роль №2: Скрипт очистки таблиц и сброса счётчиков IDENTITY для SSIS (Execute SQL Task)
-- ============================================================================

USE [VkusnoITochkaDB];
GO

DELETE FROM dbo.StockMovements;
DELETE FROM dbo.OrderItems;
DELETE FROM dbo.Orders;
DELETE FROM dbo.RestaurantStock;
DELETE FROM dbo.Recipes;
DELETE FROM dbo.MenuItems;
DELETE FROM dbo.MenuCategories;
DELETE FROM dbo.Suppliers;
DELETE FROM dbo.Ingredients;
DELETE FROM dbo.Users;
DELETE FROM dbo.Restaurants;

DBCC CHECKIDENT ('dbo.StockMovements', RESEED, 0);
DBCC CHECKIDENT ('dbo.OrderItems', RESEED, 0);
DBCC CHECKIDENT ('dbo.Orders', RESEED, 0);
DBCC CHECKIDENT ('dbo.RestaurantStock', RESEED, 0);
DBCC CHECKIDENT ('dbo.Recipes', RESEED, 0);
DBCC CHECKIDENT ('dbo.MenuItems', RESEED, 0);
DBCC CHECKIDENT ('dbo.MenuCategories', RESEED, 0);
DBCC CHECKIDENT ('dbo.Suppliers', RESEED, 0);
DBCC CHECKIDENT ('dbo.Ingredients', RESEED, 0);
DBCC CHECKIDENT ('dbo.Users', RESEED, 0);
DBCC CHECKIDENT ('dbo.Restaurants', RESEED, 0);
GO
