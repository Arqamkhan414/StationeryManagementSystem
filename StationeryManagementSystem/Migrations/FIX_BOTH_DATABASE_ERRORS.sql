-- COMPLETE FIX FOR BOTH DATABASE ERRORS
-- Execute this script in SQL Server Management Studio
-- Database: StationeryDB

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'FIXING DATABASE ERRORS - COMPLETE SCRIPT';
PRINT '========================================';

BEGIN TRANSACTION;

BEGIN TRY
    PRINT '';
    PRINT '--- ERROR 1: Making Quantity nullable in RequestItems ---';
    
    -- Check if column exists
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity')
    BEGIN
        -- Drop any constraints that prevent NULL
        IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
            WHERE TABLE_NAME = 'RequestItems' AND CONSTRAINT_TYPE = 'PRIMARY KEY')
        BEGIN
            -- Get constraint name and recreate without Quantity being NOT NULL
            DECLARE @ConstraintName NVARCHAR(128);
            
            SELECT @ConstraintName = CONSTRAINT_NAME 
            FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
            WHERE TABLE_NAME = 'RequestItems' AND CONSTRAINT_TYPE = 'PRIMARY KEY';
            
            PRINT 'Altering Quantity column to allow NULL...';
            ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
            PRINT '? Quantity column is now nullable';
        END
        ELSE
        BEGIN
            ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
            PRINT '? Quantity column is now nullable';
        END
    END
    ELSE
    BEGIN
        PRINT '?? Quantity column not found in RequestItems';
    END

    PRINT '';
    PRINT '--- ERROR 2: Adding EmployeeNo column to Notifications ---';
    
    -- Check if EmployeeNo column exists in Notifications
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        PRINT 'Adding EmployeeNo column to Notifications...';
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added to Notifications';
        
        -- Update any existing rows with default value (optional)
        PRINT 'Setting default EmployeeNo values (if any rows exist)...';
        UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
        
        -- Make it NOT NULL if you want to enforce it
        -- Uncomment next line if needed:
        -- ALTER TABLE Notifications ALTER COLUMN EmployeeNo INT NOT NULL;
    END
    ELSE
    BEGIN
        PRINT '?? EmployeeNo column already exists in Notifications';
    END

    PRINT '';
    PRINT '--- Adding Foreign Key Constraint for EmployeeNo in Notifications ---';
    
    -- Add FK constraint if it doesn't exist
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo'
        AND CONSTRAINT_TYPE = 'FOREIGN KEY')
    BEGIN
        PRINT 'Adding FK constraint...';
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo)
        ON DELETE RESTRICT;
        PRINT '? Foreign key constraint added';
    END
    ELSE
    BEGIN
        PRINT '?? Foreign key constraint already exists';
    END

    COMMIT TRANSACTION;
    PRINT '';
    PRINT '========================================';
    PRINT '? SUCCESS: All database errors fixed!';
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
PRINT 'VERIFICATION: Checking if fixes applied';
PRINT '========================================';

PRINT '';
PRINT '1. Checking RequestItems.Quantity column:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity';

PRINT '';
PRINT '2. Checking Notifications.EmployeeNo column:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';

PRINT '';
PRINT '3. Checking Foreign Key Constraint:';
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
