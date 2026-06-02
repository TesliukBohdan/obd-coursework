USE TechAccountingDB;
GO

-- 1. Перегляд довідників
SELECT * FROM Типи_Техніки;
SELECT * FROM Виробники;
SELECT * FROM Підрозділи;

-- 2. Перегляд персоналу
SELECT * FROM Працівники;

-- 3. Головна таблиця (Техніка)
SELECT * FROM Техніка;

-- 4. Результати роботи процедур (Ремонти)
SELECT * FROM Ремонти;
GO