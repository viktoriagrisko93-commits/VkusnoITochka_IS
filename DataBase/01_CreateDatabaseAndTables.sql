-- ============================================================================
-- Проект: ИС сети ресторанов «Вкусно — и точка» (VkusnoITochka_IS)
-- Версия: 1.26.12.15 | Кафедра ТИМ УрФУ
-- Роль №2: Разработчик БД и загрузки данных
-- Описание: Создание базы данных VkusnoITochkaDB, 11 таблиц в 3НФ,
--           ограничений целостности (PK, FK, CHECK, UNIQUE) и индексов.
-- ============================================================================

IF DB_ID(N'VkusnoITochkaDB') IS NULL
BEGIN
    CREATE DATABASE [VkusnoITochkaDB];
END;
GO

USE [VkusnoITochkaDB];
GO

-- 1. Рестораны сети
IF OBJECT_ID(N'dbo.Restaurants', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Restaurants (
        RestaurantID INT IDENTITY(1,1) NOT NULL,
        [Name]       NVARCHAR(100) NOT NULL,
        City         NVARCHAR(60)  NOT NULL,
        [Address]    NVARCHAR(200) NOT NULL,
        HasDriveThru BIT           NOT NULL CONSTRAINT DF_Restaurants_HasDriveThru DEFAULT (0),
        IsActive     BIT           NOT NULL CONSTRAINT DF_Restaurants_IsActive DEFAULT (1),
        CONSTRAINT PK_Restaurants PRIMARY KEY CLUSTERED (RestaurantID)
    );
END;
GO

-- 2. Пользователи системы (4 роли)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID       INT IDENTITY(1,1) NOT NULL,
        RestaurantID INT           NULL,
        [Login]      NVARCHAR(50)  NOT NULL,
        PasswordHash NVARCHAR(256) NOT NULL,
        FullName     NVARCHAR(120) NOT NULL,
        [Role]       NVARCHAR(20)  NOT NULL,
        CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserID),
        CONSTRAINT UQ_Users_Login UNIQUE ([Login]),
        CONSTRAINT CK_Users_Role CHECK ([Role] IN (N'Client', N'Cashier', N'Manager', N'Analyst')),
        CONSTRAINT FK_Users_Restaurants FOREIGN KEY (RestaurantID) REFERENCES dbo.Restaurants (RestaurantID)
    );
END;
GO

-- 3. Категории меню
IF OBJECT_ID(N'dbo.MenuCategories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MenuCategories (
        CategoryID   INT IDENTITY(1,1) NOT NULL,
        CategoryName NVARCHAR(80) NOT NULL,
        SortOrder    INT          NOT NULL CONSTRAINT DF_MenuCategories_SortOrder DEFAULT (0),
        CONSTRAINT PK_MenuCategories PRIMARY KEY CLUSTERED (CategoryID),
        CONSTRAINT UQ_MenuCategories_Name UNIQUE (CategoryName)
    );
END;
GO

-- 4. Позиции меню
IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MenuItems (
        MenuItemID  INT IDENTITY(1,1) NOT NULL,
        CategoryID  INT            NOT NULL,
        ItemName    NVARCHAR(120)  NOT NULL,
        Description NVARCHAR(400)  NULL,
        Price       NUMERIC(10, 2) NOT NULL,
        Calories    INT            NOT NULL CONSTRAINT DF_MenuItems_Calories DEFAULT (0),
        ImageUrl    NVARCHAR(300)  NULL,
        IsAvailable BIT            NOT NULL CONSTRAINT DF_MenuItems_IsAvailable DEFAULT (1),
        CONSTRAINT PK_MenuItems PRIMARY KEY CLUSTERED (MenuItemID),
        CONSTRAINT CK_MenuItems_Price CHECK (Price > 0),
        CONSTRAINT CK_MenuItems_Calories CHECK (Calories >= 0),
        CONSTRAINT FK_MenuItems_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.MenuCategories (CategoryID)
    );
END;
GO

-- 5. Ингредиенты (сырьё)
IF OBJECT_ID(N'dbo.Ingredients', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ingredients (
        IngredientID   INT IDENTITY(1,1) NOT NULL,
        IngredientName NVARCHAR(120)  NOT NULL,
        Unit           NVARCHAR(20)   NOT NULL,
        UnitCost       NUMERIC(10, 2) NOT NULL,
        MinStockLevel  NUMERIC(12, 2) NOT NULL,
        CONSTRAINT PK_Ingredients PRIMARY KEY CLUSTERED (IngredientID),
        CONSTRAINT UQ_Ingredients_Name UNIQUE (IngredientName),
        CONSTRAINT CK_Ingredients_Unit CHECK (Unit IN (N'г', N'мл', N'шт')),
        CONSTRAINT CK_Ingredients_UnitCost CHECK (UnitCost >= 0),
        CONSTRAINT CK_Ingredients_MinStock CHECK (MinStockLevel >= 0)
    );
END;
GO

-- 6. Технологические карты блюд (нормы списания ингредиентов)
IF OBJECT_ID(N'dbo.Recipes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Recipes (
        RecipeID           INT IDENTITY(1,1) NOT NULL,
        MenuItemID         INT            NOT NULL,
        IngredientID       INT            NOT NULL,
        QuantityPerPortion NUMERIC(10, 2) NOT NULL,
        CONSTRAINT PK_Recipes PRIMARY KEY CLUSTERED (RecipeID),
        CONSTRAINT UQ_Recipes_MenuItem_Ingredient UNIQUE (MenuItemID, IngredientID),
        CONSTRAINT CK_Recipes_Quantity CHECK (QuantityPerPortion > 0),
        CONSTRAINT FK_Recipes_MenuItems FOREIGN KEY (MenuItemID) REFERENCES dbo.MenuItems (MenuItemID) ON DELETE CASCADE,
        CONSTRAINT FK_Recipes_Ingredients FOREIGN KEY (IngredientID) REFERENCES dbo.Ingredients (IngredientID)
    );
END;
GO

-- 7. Текущие складские остатки по ресторанам
IF OBJECT_ID(N'dbo.RestaurantStock', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RestaurantStock (
        StockID         INT IDENTITY(1,1) NOT NULL,
        RestaurantID    INT            NOT NULL,
        IngredientID    INT            NOT NULL,
        CurrentQuantity NUMERIC(12, 2) NOT NULL,
        UpdatedAt       DATETIME2      NOT NULL CONSTRAINT DF_RestaurantStock_UpdatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_RestaurantStock PRIMARY KEY CLUSTERED (StockID),
        CONSTRAINT UQ_RestaurantStock_Rest_Ing UNIQUE (RestaurantID, IngredientID),
        CONSTRAINT CK_RestaurantStock_Qty CHECK (CurrentQuantity >= 0),
        CONSTRAINT FK_RestaurantStock_Restaurants FOREIGN KEY (RestaurantID) REFERENCES dbo.Restaurants (RestaurantID),
        CONSTRAINT FK_RestaurantStock_Ingredients FOREIGN KEY (IngredientID) REFERENCES dbo.Ingredients (IngredientID)
    );
END;
GO

-- 8. Поставщики сырья
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers (
        SupplierID   INT IDENTITY(1,1) NOT NULL,
        CompanyName  NVARCHAR(150) NOT NULL,
        ContactPhone NVARCHAR(30)  NOT NULL,
        City         NVARCHAR(60)  NOT NULL,
        CONSTRAINT PK_Suppliers PRIMARY KEY CLUSTERED (SupplierID)
    );
END;
GO

-- 9. Заказы клиентов
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders (
        OrderID        INT IDENTITY(1,1) NOT NULL,
        RestaurantID   INT            NOT NULL,
        CustomerUserID INT            NOT NULL,
        OrderDateTime  DATETIME2      NOT NULL CONSTRAINT DF_Orders_OrderDateTime DEFAULT (SYSUTCDATETIME()),
        OrderChannel   NVARCHAR(30)   NOT NULL,
        PaymentMethod  NVARCHAR(30)   NOT NULL,
        [Status]       NVARCHAR(30)   NOT NULL CONSTRAINT DF_Orders_Status DEFAULT (N'Новый'),
        TotalAmount    NUMERIC(12, 2) NOT NULL CONSTRAINT DF_Orders_TotalAmount DEFAULT (0),
        CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (OrderID),
        CONSTRAINT CK_Orders_Channel CHECK (OrderChannel IN (N'В зале', N'Навынос', N'Авто', N'Доставка')),
        CONSTRAINT CK_Orders_Status CHECK ([Status] IN (N'Новый', N'Готовится', N'Готов к выдаче', N'Выдан', N'Отменён')),
        CONSTRAINT CK_Orders_TotalAmount CHECK (TotalAmount >= 0),
        CONSTRAINT FK_Orders_Restaurants FOREIGN KEY (RestaurantID) REFERENCES dbo.Restaurants (RestaurantID),
        CONSTRAINT FK_Orders_Users FOREIGN KEY (CustomerUserID) REFERENCES dbo.Users (UserID)
    );
END;
GO

-- 10. Позиции заказов
IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems (
        OrderItemID INT IDENTITY(1,1) NOT NULL,
        OrderID     INT            NOT NULL,
        MenuItemID  INT            NOT NULL,
        Quantity    INT            NOT NULL,
        UnitPrice   NUMERIC(10, 2) NOT NULL,
        LineTotal   NUMERIC(12, 2) NOT NULL,
        CONSTRAINT PK_OrderItems PRIMARY KEY CLUSTERED (OrderItemID),
        CONSTRAINT CK_OrderItems_Qty CHECK (Quantity > 0),
        CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT CK_OrderItems_LineTotal CHECK (LineTotal >= 0),
        CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders (OrderID) ON DELETE CASCADE,
        CONSTRAINT FK_OrderItems_MenuItems FOREIGN KEY (MenuItemID) REFERENCES dbo.MenuItems (MenuItemID)
    );
END;
GO

-- 11. Журнал движения сырья (поставки, расход по заказам, списания)
IF OBJECT_ID(N'dbo.StockMovements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockMovements (
        MovementID   INT IDENTITY(1,1) NOT NULL,
        RestaurantID INT            NOT NULL,
        IngredientID INT            NOT NULL,
        SupplierID   INT            NULL,
        OrderID      INT            NULL,
        MovementType NVARCHAR(30)   NOT NULL,
        Quantity     NUMERIC(12, 2) NOT NULL,
        MovementDate DATETIME2      NOT NULL CONSTRAINT DF_StockMovements_Date DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_StockMovements PRIMARY KEY CLUSTERED (MovementID),
        CONSTRAINT CK_StockMovements_Type CHECK (MovementType IN (N'Поставка', N'Расход по заказу', N'Списание')),
        CONSTRAINT CK_StockMovements_Qty CHECK (Quantity > 0),
        CONSTRAINT FK_StockMovements_Restaurants FOREIGN KEY (RestaurantID) REFERENCES dbo.Restaurants (RestaurantID),
        CONSTRAINT FK_StockMovements_Ingredients FOREIGN KEY (IngredientID) REFERENCES dbo.Ingredients (IngredientID),
        CONSTRAINT FK_StockMovements_Suppliers FOREIGN KEY (SupplierID) REFERENCES dbo.Suppliers (SupplierID),
        CONSTRAINT FK_StockMovements_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders (OrderID)
    );
END;
GO

-- Индексы для ускорения аналитики и транзакционных запросов
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_MenuItems_Category_Available' AND object_id = OBJECT_ID(N'dbo.MenuItems'))
    CREATE NONCLUSTERED INDEX IX_MenuItems_Category_Available ON dbo.MenuItems (CategoryID, IsAvailable) INCLUDE (ItemName, Price);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_Restaurant_Date_Status' AND object_id = OBJECT_ID(N'dbo.Orders'))
    CREATE NONCLUSTERED INDEX IX_Orders_Restaurant_Date_Status ON dbo.Orders (RestaurantID, OrderDateTime DESC, [Status]) INCLUDE (OrderChannel, PaymentMethod, TotalAmount);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_OrderItems_OrderID' AND object_id = OBJECT_ID(N'dbo.OrderItems'))
    CREATE NONCLUSTERED INDEX IX_OrderItems_OrderID ON dbo.OrderItems (OrderID) INCLUDE (MenuItemID, Quantity, LineTotal);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StockMovements_Rest_Date' AND object_id = OBJECT_ID(N'dbo.StockMovements'))
    CREATE NONCLUSTERED INDEX IX_StockMovements_Rest_Date ON dbo.StockMovements (RestaurantID, MovementDate DESC) INCLUDE (IngredientID, MovementType, Quantity);
GO
