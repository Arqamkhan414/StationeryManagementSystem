-- ? FINAL CORRECTED FIX - Execute in 2 separate batches
-- Batch 1: Add the column first
-- Batch 2: Then add FK constraint

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'FIXING BOTH DATABASE ERRORS - BATCH 1';
PRINT '========================================';

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 1: Make Quantity nullable
    PRINT '';
    PRINT 'Fix 1: Making Quantity nullable...';
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity column is now nullable';
    
    COMMIT TRANSACTION;
    PRINT '? BATCH 1 SUCCESS!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR in Batch 1: ' + ERROR_MESSAGE();
END CATCH

GO

-- BATCH 2: Add EmployeeNo column
PRINT '';
PRINT '========================================';
PRINT 'FIXING BOTH DATABASE ERRORS - BATCH 2';
PRINT '========================================';

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 2: Add EmployeeNo to Notifications (with check)
    PRINT '';
    PRINT 'Fix 2: Adding EmployeeNo to Notifications...';
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added to Notifications';
    END
    ELSE
    BEGIN
        PRINT '?? EmployeeNo column already exists';
    END
    
    COMMIT TRANSACTION;
    PRINT '? BATCH 2 SUCCESS!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR in Batch 2: ' + ERROR_MESSAGE();
END CATCH

GO

-- BATCH 3: Update existing rows
PRINT '';
PRINT '========================================';
PRINT 'FIXING BOTH DATABASE ERRORS - BATCH 3';
PRINT '========================================';

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 3: Update existing rows
    PRINT '';
    PRINT 'Fix 3: Setting default values...';
    
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
        PRINT '? Default values set for existing rows';
    END
    
    COMMIT TRANSACTION;
    PRINT '? BATCH 3 SUCCESS!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR in Batch 3: ' + ERROR_MESSAGE();
END CATCH

GO

-- BATCH 4: Add FK constraint
PRINT '';
PRINT '========================================';
PRINT 'FIXING BOTH DATABASE ERRORS - BATCH 4';
PRINT '========================================';

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 4: Add FK constraint
    PRINT '';
    PRINT 'Fix 4: Adding Foreign Key constraint...';
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
        PRINT '? FK constraint added successfully';
    END
    ELSE
    BEGIN
        PRINT '?? FK constraint already exists';
    END
    
    COMMIT TRANSACTION;
    PRINT '? BATCH 4 SUCCESS!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR in Batch 4: ' + ERROR_MESSAGE();
END CATCH

GO

-- FINAL VERIFICATION
PRINT '';
PRINT '========================================';
PRINT 'FINAL VERIFICATION';
PRINT '========================================';

PRINT '';
PRINT '1. RequestItems - Quantity column:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity';

PRINT '';
PRINT '2. Notifications - EmployeeNo column:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';

PRINT '';
PRINT '3. Foreign Key constraint:';
SELECT 
    CONSTRAINT_NAME,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'Notifications' 
AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo';

PRINT '';
PRINT '========================================';
PRINT '? ALL FIXES COMPLETE!';
PRINT '========================================';
