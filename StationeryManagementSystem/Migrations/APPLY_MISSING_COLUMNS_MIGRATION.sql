-- Apply Migration: Add Missing Columns and FK to StationeryRequests
-- This script adds the missing columns that are referenced in code but don't exist in database

USE StationeryDB;

PRINT '========================================';
PRINT 'APPLYING MIGRATION: Add Missing Columns to StationeryRequests';
PRINT '========================================';

-- 1. Add WithdrawnAt column if not exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
BEGIN
    PRINT 'Adding WithdrawnAt column...';
    ALTER TABLE StationeryRequests ADD WithdrawnAt DATETIME2 NULL;
    PRINT '? WithdrawnAt column added';
END
ELSE
BEGIN
    PRINT '? WithdrawnAt column already exists';
END

-- 2. Add CancellationRequestedAt column if not exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
BEGIN
    PRINT 'Adding CancellationRequestedAt column...';
    ALTER TABLE StationeryRequests ADD CancellationRequestedAt DATETIME2 NULL;
    PRINT '? CancellationRequestedAt column added';
END
ELSE
BEGIN
    PRINT '? CancellationRequestedAt column already exists';
END

-- 3. Add CancelledAt column if not exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
BEGIN
    PRINT 'Adding CancelledAt column...';
    ALTER TABLE StationeryRequests ADD CancelledAt DATETIME2 NULL;
    PRINT '? CancelledAt column added';
END
ELSE
BEGIN
    PRINT '? CancelledAt column already exists';
END

-- 4. Add CancelledByEmployeeNo column if not exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
BEGIN
    PRINT 'Adding CancelledByEmployeeNo column...';
    ALTER TABLE StationeryRequests ADD CancelledByEmployeeNo INT NULL;
    PRINT '? CancelledByEmployeeNo column added';
END
ELSE
BEGIN
    PRINT '? CancelledByEmployeeNo column already exists';
END

-- 5. Add CancellationReason column if not exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
BEGIN
    PRINT 'Adding CancellationReason column...';
    ALTER TABLE StationeryRequests ADD CancellationReason NVARCHAR(500) NULL;
    PRINT '? CancellationReason column added';
END
ELSE
BEGIN
    PRINT '? CancellationReason column already exists';
END

-- 6. Add FK constraint for CancelledBy if not exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
    WHERE CONSTRAINT_TYPE = 'FOREIGN KEY' AND CONSTRAINT_NAME = 'FK_StationeryRequests_CancelledBy')
BEGIN
    PRINT 'Adding FK constraint for CancelledBy...';
    ALTER TABLE StationeryRequests 
    ADD CONSTRAINT FK_StationeryRequests_CancelledBy 
    FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo) ON DELETE RESTRICT;
    PRINT '? FK_StationeryRequests_CancelledBy constraint added';
END
ELSE
BEGIN
    PRINT '? FK_StationeryRequests_CancelledBy constraint already exists';
END

-- Verify all columns exist
PRINT '';
PRINT 'VERIFICATION: Checking all columns exist...';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests' 
ORDER BY COLUMN_NAME;

PRINT '';
PRINT '========================================';
PRINT '? MIGRATION COMPLETED SUCCESSFULLY';
PRINT '========================================';
