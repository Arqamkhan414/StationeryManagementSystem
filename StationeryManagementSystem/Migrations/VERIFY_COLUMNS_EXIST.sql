-- VERIFY STATIONERYREQUESTS COLUMNS
-- Run this to see what columns actually exist in database

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'VERIFYING StationeryRequests TABLE COLUMNS';
PRINT '========================================';

SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    CHARACTER_MAXIMUM_LENGTH,
    ORDINAL_POSITION
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'StationeryRequests'
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT '========================================';
PRINT 'CHECK FOREIGN KEY CONSTRAINTS';
PRINT '========================================';

SELECT 
    CONSTRAINT_NAME,
    TABLE_NAME,
    COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_NAME = 'StationeryRequests'
ORDER BY CONSTRAINT_NAME;

PRINT '';
PRINT '========================================';
PRINT 'TOTAL COLUMNS: Should be 14';
PRINT '========================================';

SELECT COUNT(*) as TotalColumns FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests';
