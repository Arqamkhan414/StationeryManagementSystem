-- ? CORRECTED SQL SCRIPT - Both Errors Fixed
-- Remove RESTRICT keyword - use simple syntax instead

USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    PRINT '========================================';
    PRINT 'FIXING BOTH DATABASE ERRORS';
    PRINT '========================================';
    
    -- Fix 1: Make Quantity nullable
    PRINT '';
    PRINT 'Fix 1: Making Quantity column nullable...';
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity column is now nullable';
    
    -- Fix 2: Add EmployeeNo to Notifications
    PRINT '';
    PRINT 'Fix 2: Adding EmployeeNo to Notifications...';
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added to Notifications';
        
        -- Set default value for existing rows
        UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
        PRINT '? Default values set for existing rows';
    END
    ELSE
    BEGIN
        PRINT '?? EmployeeNo column already exists';
    END
    
    -- Fix 3: Add FK constraint (WITHOUT RESTRICT keyword)
    PRINT '';
    PRINT 'Fix 3: Adding Foreign Key constraint...';
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
        PRINT '? Foreign key constraint added successfully';
    END
    ELSE
    BEGIN
        PRINT '?? Foreign key constraint already exists';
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
END CATCH

GO

-- VERIFICATION QUERIES
PRINT '';
PRINT '========================================';
PRINT 'VERIFICATION: Checking fixes';
PRINT '========================================';

PRINT '';
PRINT '1. RequestItems.Quantity nullable check:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity';

PRINT '';
PRINT '2. Notifications.EmployeeNo exists check:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';

PRINT '';
PRINT '3. Foreign Key constraint check:';
SELECT 
    CONSTRAINT_NAME,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'Notifications' 
AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo';

PRINT '';
PRINT '========================================';
PRINT 'VERIFICATION COMPLETE';
PRINT '========================================';
