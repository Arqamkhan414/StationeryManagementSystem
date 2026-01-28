-- SQL Script to Add Missing Columns to StationeryRequests Table
-- Run this if EF Core migrations don't work
-- USE: SQL Server Management Studio

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'Adding Missing Columns to StationeryRequests';
PRINT '========================================';

-- Check if columns exist before adding
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
BEGIN
    ALTER TABLE StationeryRequests 
    ADD CancellationReason NVARCHAR(500) NULL;
    PRINT '? Added CancellationReason column';
END
ELSE
    PRINT '??  CancellationReason column already exists';

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
BEGIN
    ALTER TABLE StationeryRequests 
    ADD CancellationRequestedAt DATETIME2 NULL;
    PRINT '? Added CancellationRequestedAt column';
END
ELSE
    PRINT '??  CancellationRequestedAt column already exists';

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
BEGIN
    ALTER TABLE StationeryRequests 
    ADD CancelledAt DATETIME2 NULL;
    PRINT '? Added CancelledAt column';
END
ELSE
    PRINT '??  CancelledAt column already exists';

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
BEGIN
    ALTER TABLE StationeryRequests 
    ADD CancelledByEmployeeNo INT NULL;
    PRINT '? Added CancelledByEmployeeNo column';
END
ELSE
    PRINT '??  CancelledByEmployeeNo column already exists';

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
BEGIN
    ALTER TABLE StationeryRequests 
    ADD WithdrawnAt DATETIME2 NULL;
    PRINT '? Added WithdrawnAt column';
END
ELSE
    PRINT '??  WithdrawnAt column already exists';

-- Add foreign key constraint if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_StationeryRequests_Users_CancelledByEmployeeNo')
BEGIN
    ALTER TABLE StationeryRequests
    ADD CONSTRAINT FK_StationeryRequests_Users_CancelledByEmployeeNo 
    FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo)
    ON DELETE RESTRICT;
    PRINT '? Added FK_StationeryRequests_Users_CancelledByEmployeeNo constraint';
END
ELSE
    PRINT '??  FK_StationeryRequests_Users_CancelledByEmployeeNo constraint already exists';

-- Verify all columns exist
PRINT '';
PRINT 'VERIFICATION: All columns in StationeryRequests table:';
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE,
    CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT '========================================';
PRINT '? Migration Complete';
PRINT '========================================';
