USE master;
GO

-- КРОК 1: Створення логінів для входу на сервер
-- Логін для адміністратора
CREATE LOGIN AdminLogin WITH PASSWORD = 'AdminStrongPassword123!';
-- Логін для менеджера
CREATE LOGIN ManagerLogin WITH PASSWORD = 'ManagerPassword456!';
GO

USE TechAccountingDB;
GO

-- КРОК 2: Створення користувачів безпосередньо в базі даних
CREATE USER AdminUser FOR LOGIN AdminLogin;
CREATE USER ManagerUser FOR LOGIN ManagerLogin;
GO

-- КРОК 3: Призначення привілеїв (прав доступу)

-- 3.1. Адміністратору надаємо повні права власника бази
ALTER ROLE db_owner ADD MEMBER AdminUser;

-- 3.2. Менеджеру надаємо обмежені права
GRANT SELECT TO ManagerUser;                             -- Дозвіл на читання всіх таблиць
GRANT INSERT ON dbo.Ремонти TO ManagerUser;              -- Дозвіл на додавання нових ремонтів
GRANT EXECUTE ON dbo.AddRepairRecord TO ManagerUser;     -- Дозвіл на запуск процедури з ЛР8
DENY DELETE TO ManagerUser;                              -- Категорична заборона на видалення даних
GO