# ? SQL SYNTAX ERROR FIXED

## Error You Got
```
Msg 156, Level 15, State 1, Line 31
Incorrect syntax near the keyword 'RESTRICT'.
```

## Root Cause
The foreign key constraint syntax was incorrect for SQL Server.

---

## ? CORRECTED SCRIPT - EXECUTE THIS NOW

### In SQL Server Management Studio:

```sql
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

-- Add FK constraint separately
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
```

### Steps:
1. Copy entire script above
2. Paste in SQL Server Management Studio
3. Execute (Ctrl+E or F5)
4. Expected output: `SUCCESS: All columns added successfully!`

---

## After SQL Execution

1. In Visual Studio: `Ctrl+Shift+B` (Rebuild)
2. Run app: `Ctrl+F5`
3. Test: Admin ? Requests page

**Error will be fixed!** ?

---

## File Location
`StationeryManagementSystem/Migrations/CORRECTED_ADD_COLUMNS.sql`
