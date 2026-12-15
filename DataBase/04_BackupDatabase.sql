-- ============================================================================
-- Проект: ИС сети ресторанов «Вкусно — и точка» (VkusnoITochka_IS)
-- Роль №2: Создание полного (FULL) резервного копирования БД в папку DataBase
-- ============================================================================

BACKUP DATABASE [VkusnoITochkaDB]
TO DISK = N'C:\Users\ё1\Desktop\проект некит\VkusnoITochka_IS\DataBase\VkusnoITochkaDB.bak'
WITH FORMAT, INIT,
NAME = N'VkusnoITochkaDB-Full Database Backup',
SKIP, NOREWIND, NOUNLOAD, STATS = 10;
GO
