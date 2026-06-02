USE TechAccountingDB;
GO

-- 1. ВИДАЛЕННЯ ТАБЛИЦЬ
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Ремонти' AND type_desc = 'USER_TABLE') DROP TABLE Ремонти;
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Техніка' AND type_desc = 'USER_TABLE') DROP TABLE Техніка;
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Працівники' AND type_desc = 'USER_TABLE') DROP TABLE Працівники;
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Підрозділи' AND type_desc = 'USER_TABLE') DROP TABLE Підрозділи;
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Виробники' AND type_desc = 'USER_TABLE') DROP TABLE Виробники;
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Типи_Техніки' AND type_desc = 'USER_TABLE') DROP TABLE Типи_Техніки;
GO

-- 2. СТВОРЕННЯ ТАБЛИЦЬ

-- Довідник типів техніки
CREATE TABLE Типи_Техніки (
    ТипID CHAR(10) PRIMARY KEY,
    Назва_Типу NVARCHAR(100) NOT NULL
);

-- Довідник виробників
CREATE TABLE Виробники (
    ВиробникID CHAR(10) PRIMARY KEY,
    Назва NVARCHAR(150) NOT NULL,
    Країна NVARCHAR(100)
);

-- Таблиця підрозділів
CREATE TABLE Підрозділи (
    ПідрозділID CHAR(10) PRIMARY KEY,
    Назва NVARCHAR(150) NOT NULL
);

-- Таблиця працівників
CREATE TABLE Працівники (
    ПрацівникID CHAR(10) PRIMARY KEY,
    Прізвище NVARCHAR(100) NOT NULL,
    Імя NVARCHAR(100) NOT NULL,
    По_батькові NVARCHAR(100),
    Посада NVARCHAR(100),
    ПідрозділID CHAR(10),
    CONSTRAINT FK_Працівники_Підрозділи FOREIGN KEY (ПідрозділID) 
        REFERENCES Підрозділи(ПідрозділID)
);

-- Головна таблиця техніки
CREATE TABLE Техніка (
    ІнвНомер CHAR(10) PRIMARY KEY,
    Назва NVARCHAR(150) NOT NULL,
    ТипID CHAR(10),
    ВиробникID CHAR(10),
    ВідпПрацівникID CHAR(10),
    Рік_Випуску INT, -- Залишено INT, бо це рік (число), а не ID
    Дата_Введення DATE DEFAULT GETDATE(),
    Серійний_Ном NVARCHAR(100),
    CONSTRAINT FK_Техніка_Типи FOREIGN KEY (ТипID) REFERENCES Типи_Техніки(ТипID),
    CONSTRAINT FK_Техніка_Виробники FOREIGN KEY (ВиробникID) REFERENCES Виробники(ВиробникID),
    CONSTRAINT FK_Техніка_Працівники FOREIGN KEY (ВідпПрацівникID) REFERENCES Працівники(ПрацівникID)
);

-- Таблиця ремонтів
CREATE TABLE Ремонти (
    РемонтID CHAR(10) PRIMARY KEY,
    ІнвНомер CHAR(10),
    Дата_Подачі DATE NOT NULL,
    Опис NVARCHAR(500),
    Дата_Вик DATE,
    Результат NVARCHAR(255),
    CONSTRAINT FK_Ремонти_Техніка FOREIGN KEY (ІнвНомер) REFERENCES Техніка(ІнвНомер)
);
GO