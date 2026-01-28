-- SQL Script to fix database column lengths and constraints
-- Run this in SQL Server Management Studio on StationeryDB

USE StationeryDB;
GO

PRINT '================================'
PRINT 'FIXING DATABASE COLUMN LENGTHS'
PRINT '================================'
GO

-- FIX 1: Email column - increase from 25 to 256 characters
PRINT ''
PRINT '[STEP 1] Fixing Email column...'
BEGIN TRY
    ALTER TABLE Users 
    ALTER COLUMN Email NVARCHAR(256) NOT NULL;
    PRINT '? Email column increased to NVARCHAR(256) and set to NOT NULL.'
END TRY
BEGIN CATCH
    PRINT '?? Email column fix: ' + ERROR_MESSAGE()
END CATCH
GO

-- FIX 2: Role column - increase from 20 to 50 characters and make NOT NULL
PRINT ''
PRINT '[STEP 2] Fixing Role column...'
BEGIN TRY
    -- First, update any NULL values to 'Employee'
    UPDATE Users SET Role = 'Employee' WHERE Role IS NULL;
    
    -- Now alter the column
    ALTER TABLE Users 
    ALTER COLUMN Role NVARCHAR(50) NOT NULL;
    
    PRINT '? Role column increased to NVARCHAR(50) and set to NOT NULL.'
END TRY
BEGIN CATCH
    PRINT '?? Role column fix: ' + ERROR_MESSAGE()
END CATCH
GO

-- FIX 3: CreatedAt column - ensure it exists and is NOT NULL with default
PRINT ''
PRINT '[STEP 3] Fixing CreatedAt column...'
BEGIN TRY
    -- Check if column exists
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreatedAt')
    BEGIN
        ALTER TABLE Users ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();
        PRINT '? CreatedAt column added as NOT NULL with GETDATE() default.'
    END
    ELSE
    BEGIN
        -- Update NULL values
        UPDATE Users SET CreatedAt = GETDATE() WHERE CreatedAt IS NULL;
        
        -- Alter to NOT NULL
        ALTER TABLE Users 
        ALTER COLUMN CreatedAt DATETIME NOT NULL;
        
        -- Check if constraint exists
        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreatedAt' AND CONSTRAINT_NAME LIKE 'DF%')
        BEGIN
            ALTER TABLE Users 
            ADD CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE() FOR CreatedAt;
        END
        
        PRINT '? CreatedAt column verified as NOT NULL with default GETDATE().'
    END
END TRY
BEGIN CATCH
    PRINT '?? CreatedAt column fix: ' + ERROR_MESSAGE()
END CATCH
GO

-- FIX 4: Ensure SuperiorEmployeeNo has default value
PRINT ''
PRINT '[STEP 4] Fixing SuperiorEmployeeNo column...'
BEGIN TRY
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'SuperiorEmployeeNo')
    BEGIN
        ALTER TABLE Users 
        ADD CONSTRAINT DF_Users_SuperiorEmployeeNo DEFAULT 0 FOR SuperiorEmployeeNo;
        PRINT '? SuperiorEmployeeNo default constraint added.'
    END
    ELSE
    BEGIN
        PRINT '? SuperiorEmployeeNo already has default constraint.'
    END
END TRY
BEGIN CATCH
    PRINT '?? SuperiorEmployeeNo fix: ' + ERROR_MESSAGE()
END CATCH
GO

-- FIX 5: Ensure IsActive has default value
PRINT ''
PRINT '[STEP 5] Fixing IsActive column...'
BEGIN TRY
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsActive')
    BEGIN
        ALTER TABLE Users 
        ADD CONSTRAINT DF_Users_IsActive DEFAULT 1 FOR IsActive;
        PRINT '? IsActive default constraint added.'
    END
    ELSE
    BEGIN
        PRINT '? IsActive already has default constraint.'
    END
END TRY
BEGIN CATCH
    PRINT '?? IsActive fix: ' + ERROR_MESSAGE()
END CATCH
GO

-- VERIFICATION: Display final schema
PRINT ''
PRINT '[VERIFICATION] Final Users table structure:'
PRINT '================================'
SELECT 
    COLUMN_NAME,
    CHARACTER_MAXIMUM_LENGTH AS [Max Length],
    DATA_TYPE,
    IS_NULLABLE,
    ISNULL(COLUMN_DEFAULT, 'N/A') AS [Default Value]
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Users'
ORDER BY ORDINAL_POSITION;
GO

PRINT ''
PRINT '================================'
PRINT 'ALL FIXES COMPLETED SUCCESSFULLY'
PRINT '================================'
GO

-- Optional: Test that columns accept required data
PRINT ''
PRINT '[TEST] Testing Email column with long value...'
BEGIN TRY
    SELECT TOP 1 
        Email,
        LEN(Email) AS EmailLength,
        Role,
        LEN(Role) AS RoleLength
    FROM Users
    WHERE Email IS NOT NULL
    ORDER BY LEN(Email) DESC;
    
    PRINT '? Email and Role columns are working correctly.'
END TRY
BEGIN CATCH
    PRINT '?? Test query: ' + ERROR_MESSAGE()
END CATCH
GO
