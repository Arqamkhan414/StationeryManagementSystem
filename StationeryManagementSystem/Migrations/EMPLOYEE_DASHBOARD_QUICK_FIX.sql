-- EMPLOYEE DASHBOARD ERROR FIX
-- Quick database column check and add missing columns

USE StationeryDB;
GO

PRINT '??????????????????????????????????????????????????????????????????????'
PRINT '?         FIXING EMPLOYEE DASHBOARD - MISSING COLUMNS                ?'
PRINT '??????????????????????????????????????????????????????????????????????'
GO

BEGIN TRANSACTION;
BEGIN TRY

    -- Check current columns
    PRINT ''
    PRINT '[1] Current StationeryRequests columns:'
    SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'StationeryRequests'
    ORDER BY ORDINAL_POSITION;

    -- Add missing columns one by one
    PRINT ''
    PRINT '[2] Adding missing columns...'

    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
    BEGIN
        ALTER TABLE StationeryRequests ADD CancellationReason NVARCHAR(500) NULL;
        PRINT '? Added CancellationReason'
    END

    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
    BEGIN
        ALTER TABLE StationeryRequests ADD CancellationRequestedAt DATETIME NULL;
        PRINT '? Added CancellationRequestedAt'
    END

    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
    BEGIN
        ALTER TABLE StationeryRequests ADD CancelledAt DATETIME NULL;
        PRINT '? Added CancelledAt'
    END

    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
    BEGIN
        ALTER TABLE StationeryRequests ADD CancelledByEmployeeNo INT NULL;
        PRINT '? Added CancelledByEmployeeNo'
    END

    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
    BEGIN
        ALTER TABLE StationeryRequests ADD WithdrawnAt DATETIME NULL;
        PRINT '? Added WithdrawnAt'
    END

    COMMIT TRANSACTION;
    
    PRINT ''
    PRINT '[3] Final verification:'
    SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'StationeryRequests'
    ORDER BY ORDINAL_POSITION;

    PRINT ''
    PRINT '??????????????????????????????????????????????????????????????????????'
    PRINT '?  ? EMPLOYEE DASHBOARD FIX COMPLETE!                             ?'
    PRINT '?                                                                    ?'
    PRINT '?  All required columns now exist in StationeryRequests table      ?'
    PRINT '?  Employee Dashboard should now load without errors               ?'
    PRINT '??????????????????????????????????????????????????????????????????????'

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR: ' + ERROR_MESSAGE();
END CATCH
GO
