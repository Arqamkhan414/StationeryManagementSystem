-- ? CORRECTED FIX - BOTH ERRORS
-- This script adds EmployeeNo column FIRST, then adds FK

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'FIXING BOTH DATABASE ERRORS - CORRECTED';
PRINT '========================================';

BEGIN TRANSACTION;
BEGIN TRY
    
    -- Fix 1: Make Quantity nullable in RequestItems
    PRINT '';
    PRINT 'Fix 1: Making Quantity nullable in RequestItems...';
    BEGIN
        ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
        PRINT '? Quantity column is now nullable';
    END
    
    -- Fix 2: Add EmployeeNo column to Notifications (if not exists)
    PRINT '';
    PRINT 'Fix 2: Adding EmployeeNo column to Notifications...';
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
            WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
        BEGIN
            ALTER TABLE Notifications ADD EmployeeNo INT NULL;
            PRINT '? EmployeeNo column added to Notifications';
        END
        ELSE
        BEGIN
            PRINT '??  EmployeeNo column already exists in Notifications';
        END
    END
    
    -- Fix 3: Add Foreign Key constraint for EmployeeNo
    PRINT '';
    PRINT 'Fix 3: Adding Foreign Key constraint...';
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
            WHERE TABLE_NAME = 'Notifications' 
            AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo'
            AND CONSTRAINT_TYPE = 'FOREIGN KEY')
        BEGIN
            ALTER TABLE Notifications
            ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
            FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
            PRINT '? FK constraint added successfully';
        END
        ELSE
        BEGIN
            PRINT '??  FK constraint already exists';
        END
    END
    
    -- Update existing rows with default EmployeeNo if needed
    PRINT '';
    PRINT 'Fix 4: Setting default values for existing rows...';
    BEGIN
        UPDATE Notifications 
        SET EmployeeNo = 1 
        WHERE EmployeeNo IS NULL;
        PRINT '? Default values set for existing rows';
    END
    
    COMMIT TRANSACTION;
    PRINT '';
    PRINT '========================================';
    PRINT '? SUCCESS: Both errors fixed!';
    PRINT '========================================';
    
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '';
    PRINT '? ERROR occurred:';
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR);
    PRINT 'Error Message: ' + ERROR_MESSAGE();
    PRINT 'Line Number: ' + CAST(ERROR_LINE() AS VARCHAR);
    PRINT '';
    PRINT '========================================';
END CATCH

GO

-- VERIFICATION
PRINT '';
PRINT '========================================';
PRINT 'VERIFICATION: Checking all fixes';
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
PRINT '2. Notifications - All columns:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Notifications'
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT '3. Foreign Key constraint:';
SELECT 
    CONSTRAINT_NAME,
    TABLE_NAME,
    COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';

PRINT '';
PRINT '========================================';
PRINT 'VERIFICATION COMPLETE';
PRINT '========================================';
