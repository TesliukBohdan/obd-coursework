USE TechAccountingDB;
GO

-- 1. Процедура для отримання списку техніки за назвою підрозділу
CREATE PROCEDURE GetTechByDepartment
    @DeptName NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT T.ІнвНомер, T.Назва, TT.Назва_Типу, P.Прізвище + ' ' + P.Імя AS Відповідальний
    FROM Техніка T
    JOIN Типи_Техніки TT ON T.ТипID = TT.ТипID
    JOIN Працівники P ON T.ВідпПрацівникID = P.ПрацівникID
    JOIN Підрозділи D ON P.ПідрозділID = D.ПідрозділID
    WHERE D.Назва = @DeptName;
END;
GO

-- 2. Процедура для швидкого додавання запису про ремонт
CREATE PROCEDURE AddRepairRecord
    @RepairID CHAR(10),
    @InvNum CHAR(10),
    @Description NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Ремонти (РемонтID, ІнвНомер, Дата_Подачі, Опис, Результат)
    VALUES (@RepairID, @InvNum, GETDATE(), @Description, N'В процесі');
    
    PRINT 'Запис про ремонт успішно додано.';
END;
GO