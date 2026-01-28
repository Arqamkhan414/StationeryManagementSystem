-- SQL Script to verify and fix Users table structure
-- Run this in SQL Server Management Studio on StationeryDB database

PRINT '========================================='
PRINT 'Users Table Verification and Repair'
PRINT '========================================='
GO

-- 1. Check Users table structure
PRINT ''
PRINT '[STEP 1] Checking Users table columns...'
PRINT ''

SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE, 
    COLUMN_DEFAULT,
    CHARACTER_MAXIMUM_LENGTH,
    NUMERIC_PRECISION,
    NUMERIC_SCALE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Users'
ORDER BY ORDINAL_POSITION;

GO

-- 2. Add missing columns if they don't exist

PRINT ''
PRINT '[STEP 2] Adding missing columns...'
PRINT ''

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreatedAt')
BEGIN
    ALTER TABLE [dbo].[Users] 
    ADD [CreatedAt] DATETIME DEFAULT GETDATE();
    PRINT 'CreatedAt column added successfully.'
END
ELSE
BEGIN
    PRINT 'CreatedAt column already exists.'
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'SuperiorEmployeeNo')
BEGIN
    ALTER TABLE [dbo].[Users] 
    ADD [SuperiorEmployeeNo] INT DEFAULT 0;
    PRINT 'SuperiorEmployeeNo column added successfully.'
END
ELSE
BEGIN
    PRINT 'SuperiorEmployeeNo column already exists.'
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE [dbo].[Users] 
    ADD [IsActive] BIT DEFAULT 1;
    PRINT 'IsActive column added successfully.'
END
ELSE
BEGIN
    PRINT 'IsActive column already exists.'
END
GO

-- 3. Verify all required columns exist

PRINT ''
PRINT '[STEP 3] Final verification of all required columns...'
PRINT ''

SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'EmployeeNo') THEN '? EmployeeNo'
        ELSE '? EmployeeNo MISSING' 
    END AS [Column Status]
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'Name') THEN '? Name'
        ELSE '? Name MISSING' 
    END
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'Email') THEN '? Email'
        ELSE '? Email MISSING' 
    END
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'Role') THEN '? Role'
        ELSE '? Role MISSING' 
    END
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'PasswordHash') THEN '? PasswordHash'
        ELSE '? PasswordHash MISSING' 
    END
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'SuperiorEmployeeNo') THEN '? SuperiorEmployeeNo'
        ELSE '? SuperiorEmployeeNo MISSING' 
    END
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsActive') THEN '? IsActive'
        ELSE '? IsActive MISSING' 
    END
UNION ALL
SELECT 
    CASE 
        WHEN EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreatedAt') THEN '? CreatedAt'
        ELSE '? CreatedAt MISSING' 
    END;

GO

-- 4. Display current Users table structure
PRINT ''
PRINT '[STEP 4] Current Users table structure:'
PRINT ''

SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    ISNULL(COLUMN_DEFAULT, 'N/A') AS [Default Value],
    ISNULL(CHARACTER_MAXIMUM_LENGTH, 0) AS [Max Length]
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Users'
ORDER BY ORDINAL_POSITION;

GO

-- 5. Check for any constraints and indexes
PRINT ''
PRINT '[STEP 5] Constraints and Indexes on Users table:'
PRINT ''

SELECT 
    tc.TABLE_NAME,
    tc.CONSTRAINT_NAME,
    tc.CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
WHERE tc.TABLE_NAME = 'Users'
ORDER BY tc.CONSTRAINT_TYPE, tc.CONSTRAINT_NAME;

GO

-- 6. Display record count
PRINT ''
PRINT '[STEP 6] Current Users table statistics:'
PRINT ''

SELECT 
    'Users' AS [Table Name],
    COUNT(*) AS [Record Count]
FROM [Users];

GO

-- 7. Sample query to verify data integrity
PRINT ''
PRINT '[STEP 7] Sample Users (first 5 records):'
PRINT ''

SELECT TOP 5
    EmployeeNo,
    Name,
    Email,
    Role,
    ISNULL(SuperiorEmployeeNo, 0) AS SuperiorEmployeeNo,
    IsActive,
    CreatedAt
FROM [Users]
ORDER BY EmployeeNo;

GO

PRINT ''
PRINT '========================================='
PRINT 'Verification completed successfully!'
PRINT '========================================='
GO
