-- CORRECTED SQL SCRIPT - Execute this instead
-- This script adds missing columns to StationeryRequests table

USE StationeryDB;
GO

PRINT '========================================';
PRINT 'ADDING MISSING COLUMNS TO StationeryRequests';
PRINT '========================================';

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Add CancellationReason column
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancellationReason NVARCHAR(500) NULL;
        PRINT 'OK: Added CancellationReason';
    END
    ELSE
        PRINT 'SKIP: CancellationReason already exists';

    -- 2. Add CancellationRequestedAt column
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancellationRequestedAt DATETIME2 NULL;
        PRINT 'OK: Added CancellationRequestedAt';
    END
    ELSE
        PRINT 'SKIP: CancellationRequestedAt already exists';

    -- 3. Add CancelledAt column
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancelledAt DATETIME2 NULL;
        PRINT 'OK: Added CancelledAt';
    END
    ELSE
        PRINT 'SKIP: CancelledAt already exists';

    -- 4. Add CancelledByEmployeeNo column
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancelledByEmployeeNo INT NULL;
        PRINT 'OK: Added CancelledByEmployeeNo';
    END
    ELSE
        PRINT 'SKIP: CancelledByEmployeeNo already exists';

    -- 5. Add WithdrawnAt column
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD WithdrawnAt DATETIME2 NULL;
        PRINT 'OK: Added WithdrawnAt';
    END
    ELSE
        PRINT 'SKIP: WithdrawnAt already exists';

    COMMIT TRANSACTION;
    PRINT '';
    PRINT 'SUCCESS: All columns added successfully!';
    
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
END CATCH

GO

-- Add FK constraint separately (if it doesn't exist)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
    WHERE TABLE_NAME = 'StationeryRequests' 
    AND CONSTRAINT_NAME = 'FK_StationeryRequests_Users_CancelledByEmployeeNo')
BEGIN
    ALTER TABLE StationeryRequests
    ADD CONSTRAINT FK_StationeryRequests_Users_CancelledByEmployeeNo 
    FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo);
    PRINT 'OK: Added FK constraint';
END
ELSE
    PRINT 'SKIP: FK constraint already exists';

GO

-- Verification
PRINT '';
PRINT 'VERIFICATION: Checking if columns exist...';
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
AND COLUMN_NAME IN ('CancellationReason', 'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo', 'WithdrawnAt')
ORDER BY COLUMN_NAME;

PRINT '';
PRINT '========================================';
PRINT 'EXECUTION COMPLETE';
PRINT '========================================';
