# Инструкция по ERDPlus и сборке пакета SSIS (`Package.dtsx`) — Роль №2

## 1. Концептуальная модель в ERDPlus (для п. 2.1–2.2 отчёта)
1. Перейдите на [https://erdplus.com](https://erdplus.com) и создайте новую **ER Diagram**.
2. Добавьте 11 сущностей: `Restaurants`, `Users`, `MenuCategories`, `MenuItems`, `Ingredients`, `Recipes`, `RestaurantStock`, `Suppliers`, `Orders`, `OrderItems`, `StockMovements` (состав полей см. в `DataBase/01_CreateDatabaseAndTables.sql`).
3. Свяжите таблицы связями `1:N`, затем нажмите **Export → PNG** (для `Рисунок 2.1`) и **Convert to Relational Schema → Generate SQL** (для `Рисунок 2.2`).

## 2. Сборка пакета SSIS (`Package.dtsx`) в Visual Studio 2022
1. Откройте Visual Studio 2022 с установленным расширением **SQL Server Integration Services Projects**.
2. Создайте проект **Integration Services Project** с именем `Vkusno_IS` в папке `VkusnoITochka_IS/IS/`.
3. В **Control Flow (Поток управления)**:
   - Добавьте задачу **Execute SQL Task («Выполнение SQL»)** → подключите к `localhost\SQLEXPRESS`, БД `VkusnoITochkaDB` → вставьте SQL-код из `DataBase/03_ResetAndReseed.sql` (сделайте скриншот для `Рисунок 2.4`).
   - Добавьте задачи **Data Flow Task («Поток данных»)** для таблиц в порядке внешних ключей:
     1. `Restaurants`, `Users`, `MenuCategories`, `Suppliers`, `Ingredients`
     2. `MenuItems`, `Recipes`, `RestaurantStock`
     3. `Orders` → `OrderItems` → `StockMovements`
   - Внутри каждого потока соедините **Excel Source** (файл `IS/VkusnoTestData.xlsx`) → **ADO.NET Destination** (соответствующая таблица в `VkusnoITochkaDB`).
4. Нажмите **Пуск (Start)** и дождитесь зелёных галочек на всех задачах (скриншот для `Рисунок 2.7`).
