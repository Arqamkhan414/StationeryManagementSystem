# ? REQUEST CREATE ERROR - IMMEDIATE FIX

## ?????? (Problem)
```
Failed to create request due to database error. Please try again.
```

**????:** Database ??? 5 columns ???? ??? ?? application ?? ??????

---

## ? ????? ?? ??? (DO THIS NOW)

### 1. SQL Server Management Studio ????

### 2. ?? ???? SQL Script ???? ???:

```sql
USE StationeryDB;
GO

PRINT '========================================';
PRINT 'ADDING MISSING COLUMNS TO StationeryRequests';
PRINT '========================================';

BEGIN TRANSACTION;

BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancellationReason NVARCHAR(500) NULL;
        PRINT 'OK: Added CancellationReason';
    END
    ELSE
        PRINT 'SKIP: CancellationReason already exists';

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancellationRequestedAt DATETIME2 NULL;
        PRINT 'OK: Added CancellationRequestedAt';
    END
    ELSE
        PRINT 'SKIP: CancellationRequestedAt already exists';

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancelledAt DATETIME2 NULL;
        PRINT 'OK: Added CancelledAt';
    END
    ELSE
        PRINT 'SKIP: CancelledAt already exists';

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancelledByEmployeeNo INT NULL;
        PRINT 'OK: Added CancelledByEmployeeNo';
    END
    ELSE
        PRINT 'SKIP: CancelledByEmployeeNo already exists';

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

### 3. Execute ??? (Ctrl+E ?? F5)

### 4. Expected Output:
```
SUCCESS: All columns added successfully!

VERIFICATION: Checking if columns exist...
5 rows - ??? columns ??? ?????
```

---

## ??? Visual Studio ??? (Then in Visual Studio)

1. **Rebuild:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`
3. **Test:** Employee ? Create Request

**?? ??? ?????!** ?

---

## ??? ??? ?? error ??:

```sql
-- ?? query ????? verify ???:
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
AND COLUMN_NAME IN ('CancellationReason', 'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo', 'WithdrawnAt');
```

**Result: 5 rows ??? ?????**

---

**File Location:** `StationeryManagementSystem/Migrations/CORRECTED_ADD_COLUMNS.sql`
