USE TechAccountingDB;
GO

-- 1. Тригер для заборони введення майбутнього року випуску
CREATE TRIGGER trg_CheckReleaseYear
ON Техніка
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT * FROM inserted WHERE Рік_Випуску > YEAR(GETDATE()))
    BEGIN
        RAISERROR ('Помилка: Рік випуску не може бути в майбутньому!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 2. Тригер, який при видаленні техніки автоматично видаляє всі пов'язані ремонти
-- (Це забезпечує каскадне очищення, якщо воно не налаштоване в схемі)
CREATE TRIGGER trg_DeleteTechRepairs
ON Техніка
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @InvID CHAR(10);
    SELECT @InvID = ІнвНомер FROM deleted;
    
    DELETE FROM Ремонти WHERE ІнвНомер = @InvID;
    DELETE FROM Техніка WHERE ІнвНомер = @InvID;
    
    PRINT 'Техніку та пов’язану історію ремонтів видалено.';
END;
GO