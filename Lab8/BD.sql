USE TechAccountingDB;
GO

-- Більше не додаємо працівника та техніку, вони вже є в базі!

-- Викликаємо процедуру з НОВИМ ID ремонту (наприклад, REP002)
EXEC AddRepairRecord 
    @RepairID = 'REP002', 
    @InvNum = 'INV001', 
    @Description = N'Профілактика та чистка';
GO