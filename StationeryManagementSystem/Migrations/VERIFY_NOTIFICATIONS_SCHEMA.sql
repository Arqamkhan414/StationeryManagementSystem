-- VERIFY CURRENT NOTIFICATIONS TABLE SCHEMA
-- Run this to see what columns exist

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'CHECKING NOTIFICATIONS TABLE SCHEMA';
PRINT '========================================';

PRINT '';
PRINT 'Current columns in Notifications table:';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Notifications'
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'Total columns: ';
SELECT COUNT(*) as ColumnCount FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Notifications';

PRINT '';
PRINT 'Foreign keys in Notifications:';
SELECT 
    CONSTRAINT_NAME,
    TABLE_NAME,
    COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_NAME = 'Notifications'
ORDER BY CONSTRAINT_NAME;

PRINT '';
PRINT '========================================';
