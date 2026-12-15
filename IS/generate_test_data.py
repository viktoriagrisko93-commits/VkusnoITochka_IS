# -*- coding: utf-8 -*-
"""
Генератор реалистичных тестовых данных для ИС «Вкусно — и точка» (Роль №2).
Создаёт:
1) IS/VkusnoTestData.xlsx — многолистовой источник для SSIS (Package.dtsx)
2) DataBase/05_SeedDatabase.sql — T-SQL скрипт мгновенного наполнения БД
"""
import hashlib
import os
import random
from datetime import datetime, timedelta
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment

random.seed(20261215)

BASE_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
XLSX_PATH = os.path.join(BASE_DIR, "IS", "VkusnoTestData.xlsx")
SEED_SQL_PATH = os.path.join(BASE_DIR, "DataBase", "05_SeedDatabase.sql")


def sha256_hex(text: str) -> str:
    return hashlib.sha256(text.encode("utf-8")).hexdigest()


# 1. Рестораны (5)
restaurants = [
    (1, "Вкусно — и точка (ТЦ Гринвич)", "Екатеринбург", "ул. 8 Марта, 46", 0, 1),
    (2, "Вкусно — и точка (Проспект Космонавтов)", "Екатеринбург", "пр. Космонавтов, 23А", 1, 1),
    (3, "Вкусно — и точка (ТЦ Мега)", "Екатеринбург", "ул. Металлургов, 87", 1, 1),
    (4, "Вкусно — и точка (Пушкинская)", "Москва", "ул. Большая Бронная, 29", 0, 1),
    (5, "Вкусно — и точка (Баумана)", "Казань", "ул. Баумана, 51", 0, 1),
]

# 2. Пользователи (все пароли в демо: 123456)
demo_hash = sha256_hex("123456")
users = [
    (1, None, "client1", demo_hash, "Иванов Алексей Сергеевич", "Client", "2026-11-01 10:00:00"),
    (2, None, "client2", demo_hash, "Смирнова Мария Андреевна", "Client", "2026-11-03 14:20:00"),
    (3, None, "client3", demo_hash, "Кузнецов Дмитрий Олегович", "Client", "2026-11-05 18:15:00"),
    (4, 1, "cashier1", demo_hash, "Петрова Елена Викторовна", "Cashier", "2026-11-01 09:00:00"),
    (5, 2, "cashier2", demo_hash, "Соколов Артём Игоревич", "Cashier", "2026-11-01 09:00:00"),
    (6, 1, "manager1", demo_hash, "Волкова Анна Николаевна", "Manager", "2026-11-01 08:30:00"),
    (7, 2, "manager2", demo_hash, "Морозов Павел Владимирович", "Manager", "2026-11-01 08:30:00"),
    (8, None, "analyst1", demo_hash, "Лебедева Ольга Евгеньевна", "Analyst", "2026-11-01 08:00:00"),
]

# 3. Категории меню (6)
categories = [
    (1, "Бургеры и роллы", 1),
    (2, "Курица и морепродукты", 2),
    (3, "Картофель и стартеры", 3),
    (4, "Десерты", 4),
    (5, "Холодные напитки", 5),
    (6, "Кофе и чай", 6),
]

# 4. Позиции меню (22)
menu_items = [
    (1, 1, "Биг Хит", "Два бифштекса из говядины, сыр Чеддер, салат Айсберг, огурцы и соус Биг Хит", 199.00, 524, "/images/menu/bighit.png", 1),
    (2, 1, "Гранд", "Сочный бифштекс из говядины с сыром Чеддер, свежим луком и горчичным соусом", 189.00, 510, "/images/menu/grand.png", 1),
    (3, 1, "Гранд Де Люкс", "Бифштекс из говядины, сыр Чеддер, томат, салат Айсберг и фирменный соус", 219.00, 565, "/images/menu/granddelux.png", 1),
    (4, 1, "Двойной Чизбургер", "Два бифштекса, два ломтика сыра Чеддер, маринованные огурцы и кетчуп", 169.00, 445, "/images/menu/doublecheese.png", 1),
    (5, 1, "Чикен Премьер", "Куриная котлета в хрустящей панировке, бекон, сыр Чеддер и томат", 185.00, 490, "/images/menu/chickenpremier.png", 1),
    (6, 1, "Цезарь Ролл", "Пшеничная тортилья с куриным стрипсом, салатом Айсберг, томатом и соусом Цезарь", 195.00, 430, "/images/menu/caesarroll.png", 1),
    (7, 2, "Наггетсы 6 шт.", "Хрустящие кусочки нежного куриного филе в золотистой панировке", 119.00, 265, "/images/menu/nuggets6.png", 1),
    (8, 2, "Наггетсы 9 шт.", "Большая порция куриных наггетсов в золотистой панировке", 159.00, 395, "/images/menu/nuggets9.png", 1),
    (9, 2, "Стрипсы 3 шт.", "Три сочных кусочка куриного филе в хрустящей острой панировке", 149.00, 310, "/images/menu/strips3.png", 1),
    (10, 2, "Креветки 4 шт.", "Королевские креветки в хрустящей панировке", 209.00, 240, "/images/menu/shrimp4.png", 1),
    (11, 3, "Картофель Фри средний", "Золотистые ломтики картофеля фри с морской солью", 99.00, 330, "/images/menu/fries_m.png", 1),
    (12, 3, "Картофель Фри большой", "Большая порция золотистого картофеля фри", 129.00, 435, "/images/menu/fries_l.png", 1),
    (13, 3, "Гранд Фри", "Картофель фри с сырным соусом и хрустящим луком", 159.00, 490, "/images/menu/grandfries.png", 1),
    (14, 3, "Соус Сырный", "Нежный сырный соус в индивидуальной упаковке", 49.00, 120, "/images/menu/cheese_sauce.png", 1),
    (15, 4, "Пирожок вишнёвый", "Хрустящий горячий пирожок с начинкой из спелой вишни", 79.00, 250, "/images/menu/cherry_pie.png", 1),
    (16, 4, "Айс Де Люкс Шоколадный", "Нежное ванильное мороженое с шоколадным топпингом", 125.00, 290, "/images/menu/icedelux.png", 1),
    (17, 5, "Добрый Кола 0.5 л", "Освежающий газированный напиток", 109.00, 210, "/images/menu/cola.png", 1),
    (18, 5, "Добрый Апельсин 0.5 л", "Газированный напиток со вкусом апельсина", 109.00, 195, "/images/menu/orange.png", 1),
    (19, 5, "Липтон Зелёный чай 0.5 л", "Холодный зелёный чай со вкусом лимона", 115.00, 145, "/images/menu/lipton.png", 1),
    (20, 6, "Капучино 0.3 л", "Классический капучино из 100% арабики с нежной молочной пенкой", 139.00, 115, "/images/menu/cappuccino.png", 1),
    (21, 6, "Латте 0.3 л", "Мягкий кофейный напиток с большим количеством молока", 145.00, 140, "/images/menu/latte.png", 1),
    (22, 6, "Американо 0.2 л", "Бодрящий чёрный кофе из зёрен 100% арабики", 105.00, 10, "/images/menu/americano.png", 1),
]

# 5. Ингредиенты (22)
ingredients = [
    (1, "Булочка с кунжутом", "шт", 14.50, 150.00),
    (2, "Бифштекс из говядины", "шт", 38.00, 200.00),
    (3, "Куриное филе в панировке", "шт", 36.00, 120.00),
    (4, "Сыр Чеддер ломтик", "шт", 11.00, 250.00),
    (5, "Соус Биг Хит", "г", 0.35, 3000.00),
    (6, "Соус Цезарь", "г", 0.38, 2000.00),
    (7, "Салат Айсберг", "г", 0.28, 3500.00),
    (8, "Томат свежий", "г", 0.22, 2500.00),
    (9, "Огурцы маринованные", "г", 0.25, 2000.00),
    (10, "Тортилья пшеничная", "шт", 16.00, 100.00),
    (11, "Наггетсы п/ф", "шт", 7.50, 400.00),
    (12, "Стрипсы куриные п/ф", "шт", 21.00, 180.00),
    (13, "Креветки в панировке п/ф", "шт", 26.00, 100.00),
    (14, "Картофель фри п/ф", "г", 0.19, 15000.00),
    (15, "Соус Сырный порц.", "шт", 12.00, 150.00),
    (16, "Пирожок вишнёвый п/ф", "шт", 22.00, 80.00),
    (17, "Смесь для мороженого", "мл", 0.16, 6000.00),
    (18, "Сироп Добрый Кола", "мл", 0.08, 12000.00),
    (19, "Сироп Добрый Апельсин", "мл", 0.08, 10000.00),
    (20, "Чай Липтон концентрат", "мл", 0.09, 8000.00),
    (21, "Зёрна кофе Арабика", "г", 1.85, 2500.00),
    (22, "Молоко 3.2%", "мл", 0.11, 10000.00),
]

# 6. Технологические карты (Recipes)
recipes_raw = [
    # Биг Хит
    (1, 1, 1), (1, 2, 2), (1, 4, 1), (1, 5, 25), (1, 7, 25), (1, 9, 15),
    # Гранд
    (2, 1, 1), (2, 2, 1), (2, 4, 2), (2, 9, 12),
    # Гранд Де Люкс
    (3, 1, 1), (3, 2, 1), (3, 4, 1), (3, 7, 20), (3, 8, 25), (3, 5, 20),
    # Двойной Чизбургер
    (4, 1, 1), (4, 2, 2), (4, 4, 2), (4, 9, 12),
    # Чикен Премьер
    (5, 1, 1), (5, 3, 1), (5, 4, 1), (5, 7, 20), (5, 8, 20), (5, 6, 20),
    # Цезарь Ролл
    (6, 10, 1), (6, 12, 2), (6, 7, 30), (6, 8, 25), (6, 6, 25),
    # Наггетсы 6 / 9
    (7, 11, 6), (8, 11, 9),
    # Стрипсы 3
    (9, 12, 3),
    # Креветки 4
    (10, 13, 4),
    # Картофель Фри ср / бол / Гранд Фри
    (11, 14, 110), (12, 14, 150), (13, 14, 150), (13, 15, 1),
    # Соус Сырный
    (14, 15, 1),
    # Пирожок вишнёвый
    (15, 16, 1),
    # Айс Де Люкс
    (16, 17, 160),
    # Напитки
    (17, 18, 500), (18, 19, 500), (19, 20, 500),
    # Кофе
    (20, 21, 14), (20, 22, 180),
    (21, 21, 14), (21, 22, 220),
    (22, 21, 14),
]
recipes = [(idx + 1, m, i, float(q)) for idx, (m, i, q) in enumerate(recipes_raw)]

# 7. Поставщики (5)
suppliers = [
    (1, "ООО «Мираторг-Запад»", "+7 (495) 660-12-30", "Москва"),
    (2, "АО «Белая Дача Трейдинг»", "+7 (495) 780-45-10", "Москва"),
    (3, "ООО «МакКейн Фудс Рус»", "+7 (495) 933-22-11", "Тула"),
    (4, "ООО «Мултон Партнерс»", "+7 (800) 200-22-22", "Екатеринбург"),
    (5, "ООО «Хохланд Руссланд»", "+7 (495) 785-08-90", "Москва"),
]

# 8. Складские остатки (RestaurantStock) — 5 * 22 = 110 строк
stock_rows = []
stock_map = {}
sid = 1
now_str = "2026-12-15 08:00:00"
for r_id, *_ in restaurants:
    for i_id, _, _, _, min_lvl in ingredients:
        # Намеренно создаём несколько критических и низких остатков для аналитики
        if (r_id == 1 and i_id in (2, 14)) or (r_id == 2 and i_id in (11, 21)):
            qty = round(min_lvl * 0.65, 2)  # Критично
        elif (r_id == 1 and i_id in (4, 16)) or (r_id == 3 and i_id == 1):
            qty = round(min_lvl * 1.25, 2)  # Низкий запас
        else:
            qty = round(min_lvl * random.uniform(2.2, 4.5), 2)
        stock_rows.append((sid, r_id, i_id, qty, now_str))
        stock_map[(r_id, i_id)] = qty
        sid += 1

# 9-10. Заказы (90 исторических + текущие) и позиции заказов
channels = ["В зале", "Навынос", "Авто", "Доставка"]
payments = ["Банковская карта", "СБП", "Наличные"]
price_map = {m[0]: m[4] for m in menu_items}

orders = []
order_items = []
stock_movements = []
oi_id = 1
sm_id = 1

# Сначала добавим начальные поставки от поставщиков (25 записей)
for r_id, *_ in restaurants:
    for i_id in [1, 2, 3, 4, 14]:
        sup_id = ((i_id - 1) % len(suppliers)) + 1
        min_lvl = ingredients[i_id - 1][4]
        qty = round(min_lvl * 3.0, 2)
        dt = (datetime(2026, 12, 1, 7, 30) + timedelta(days=r_id)).strftime("%Y-%m-%d %H:%M:%S")
        stock_movements.append((sm_id, r_id, i_id, sup_id, None, "Поставка", qty, dt))
        sm_id += 1

base_dt = datetime(2026, 12, 15, 12, 30, 0)
for o_id in range(1, 91):
    r_id = ((o_id - 1) % 5) + 1
    cust_id = random.choice([1, 2, 3])
    # Последние 6 заказов — свежие сегодняшние, часть в работе для кассира
    if o_id >= 85:
        dt_obj = base_dt - timedelta(minutes=(90 - o_id) * 8)
        status = random.choice(["Новый", "Готовится", "Готов к выдаче"])
    elif o_id in (14, 42, 68):
        dt_obj = base_dt - timedelta(days=random.randint(1, 12), hours=random.randint(1, 8))
        status = "Отменён"
    else:
        dt_obj = base_dt - timedelta(days=random.randint(0, 13), hours=random.randint(1, 10))
        status = "Выдан"

    ch = random.choice(channels)
    if ch == "Авто" and restaurants[r_id - 1][4] == 0:
        ch = "Навынос"
    pm = random.choice(payments)

    chosen_items = random.sample(menu_items, k=random.randint(2, 4))
    total = 0.0
    for item in chosen_items:
        qty = random.randint(1, 2)
        unit_price = item[4]
        line_total = round(qty * unit_price, 2)
        total += line_total
        order_items.append((oi_id, o_id, item[0], qty, unit_price, line_total))
        oi_id += 1

        if status != "Отменён":
            for _, rm_id, ri_id, r_qty in recipes:
                if rm_id == item[0]:
                    used = round(r_qty * qty, 2)
                    stock_movements.append((sm_id, r_id, ri_id, None, o_id, "Расход по заказу", used, dt_obj.strftime("%Y-%m-%d %H:%M:%S")))
                    sm_id += 1

    orders.append((o_id, r_id, cust_id, dt_obj.strftime("%Y-%m-%d %H:%M:%S"), ch, pm, status, round(total, 2)))

# Несколько списаний брака
for r_id in [1, 2, 3]:
    stock_movements.append((sm_id, r_id, 7, None, None, "Списание", 150.0, "2026-12-14 22:15:00"))
    sm_id += 1

# --- Создание Excel-книги IS/VkusnoTestData.xlsx ---
wb = Workbook()
wb.remove(wb.active)

header_fill = PatternFill(start_color="264F36", end_color="264F36", fill_type="solid")
header_font = Font(color="FFFFFF", bold=True, name="Calibri", size=11)

sheets_data = [
    ("Restaurants", ["RestaurantID", "Name", "City", "Address", "HasDriveThru", "IsActive"], restaurants),
    ("Users", ["UserID", "RestaurantID", "Login", "PasswordHash", "FullName", "Role", "CreatedAt"], users),
    ("MenuCategories", ["CategoryID", "CategoryName", "SortOrder"], categories),
    ("MenuItems", ["MenuItemID", "CategoryID", "ItemName", "Description", "Price", "Calories", "ImageUrl", "IsAvailable"], menu_items),
    ("Ingredients", ["IngredientID", "IngredientName", "Unit", "UnitCost", "MinStockLevel"], ingredients),
    ("Recipes", ["RecipeID", "MenuItemID", "IngredientID", "QuantityPerPortion"], recipes),
    ("RestaurantStock", ["StockID", "RestaurantID", "IngredientID", "CurrentQuantity", "UpdatedAt"], stock_rows),
    ("Suppliers", ["SupplierID", "CompanyName", "ContactPhone", "City"], suppliers),
    ("Orders", ["OrderID", "RestaurantID", "CustomerUserID", "OrderDateTime", "OrderChannel", "PaymentMethod", "Status", "TotalAmount"], orders),
    ("OrderItems", ["OrderItemID", "OrderID", "MenuItemID", "Quantity", "UnitPrice", "LineTotal"], order_items),
    ("StockMovements", ["MovementID", "RestaurantID", "IngredientID", "SupplierID", "OrderID", "MovementType", "Quantity", "MovementDate"], stock_movements),
]

for sheet_name, headers, rows in sheets_data:
    ws = wb.create_sheet(title=sheet_name)
    ws.append(headers)
    for col_idx in range(1, len(headers) + 1):
        cell = ws.cell(row=1, column=col_idx)
        cell.fill = header_fill
        cell.font = header_font
        cell.alignment = Alignment(horizontal="center", vertical="center")
    for row in rows:
        ws.append(list(row))
    for col in ws.columns:
        max_len = max(len(str(c.value or "")) for c in col)
        ws.column_dimensions[col[0].column_letter].width = min(max_len + 4, 48)

wb.save(XLSX_PATH)


def sql_val(v):
    if v is None:
        return "NULL"
    if isinstance(v, bool):
        return "1" if v else "0"
    if isinstance(v, (int, float)):
        return str(v)
    escaped = str(v).replace("'", "''")
    return f"N'{escaped}'"


# --- Создание DataBase/05_SeedDatabase.sql ---
lines = [
    "-- ============================================================================",
    "-- Проект: ИС сети ресторанов «Вкусно — и точка» (VkusnoITochka_IS)",
    "-- Версия: 1.26.12.15 | Кафедра ТИМ УрФУ",
    "-- Роль №2: Скрипт наполнения БД реалистичными тестовыми данными",
    "-- Пароль для всех тестовых учётных записей: 123456",
    "-- ============================================================================",
    "",
    "USE [VkusnoITochkaDB];",
    "GO",
    "SET NOCOUNT ON;",
    "",
    "-- Предварительная очистка и сброс IDENTITY",
    "DELETE FROM dbo.StockMovements;",
    "DELETE FROM dbo.OrderItems;",
    "DELETE FROM dbo.Orders;",
    "DELETE FROM dbo.RestaurantStock;",
    "DELETE FROM dbo.Recipes;",
    "DELETE FROM dbo.MenuItems;",
    "DELETE FROM dbo.MenuCategories;",
    "DELETE FROM dbo.Suppliers;",
    "DELETE FROM dbo.Ingredients;",
    "DELETE FROM dbo.Users;",
    "DELETE FROM dbo.Restaurants;",
    "",
    "DBCC CHECKIDENT ('dbo.StockMovements', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.OrderItems', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.Orders', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.RestaurantStock', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.Recipes', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.MenuItems', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.MenuCategories', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.Suppliers', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.Ingredients', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.Users', RESEED, 0);",
    "DBCC CHECKIDENT ('dbo.Restaurants', RESEED, 0);",
    "GO",
    "",
]

for table_name, headers, rows in sheets_data:
    cols_str = ", ".join(f"[{h}]" for h in headers)
    lines.append(f"SET IDENTITY_INSERT dbo.[{table_name}] ON;")
    for row in rows:
        vals_str = ", ".join(sql_val(v) for v in row)
        lines.append(f"INSERT INTO dbo.[{table_name}] ({cols_str}) VALUES ({vals_str});")
    lines.append(f"SET IDENTITY_INSERT dbo.[{table_name}] OFF;")
    lines.append("GO")
    lines.append("")

with open(SEED_SQL_PATH, "w", encoding="utf-8") as f:
    f.write("\n".join(lines))

print(f"Created {XLSX_PATH} and {SEED_SQL_PATH}")
