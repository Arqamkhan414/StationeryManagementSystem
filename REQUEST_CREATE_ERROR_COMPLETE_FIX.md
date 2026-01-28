# REQUEST CREATE ERROR - COMPLETE FIX

## ? Current Error
```
Failed to create request due to database error. Please try again.
```

**Location:** http://localhost:5000/Employee/CreateRequest

**Root Cause:** Database table `StationeryRequests` missing 5 columns

---

## ? SOLUTION - EXECUTE SQL NOW

### In SQL Server Management Studio:

**Copy-Paste This Complete Script:**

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

### Steps:
1. Open SQL Server Management Studio
2. Select Database: `StationeryDB`
3. Copy entire script above
4. Paste into Query window
5. Execute (Ctrl+E)
6. Wait for: `SUCCESS: All columns added successfully!`

---

## Then Rebuild & Test

### In Visual Studio:
1. **Rebuild Solution:** `Ctrl+Shift+B`
2. **Run Application:** `Ctrl+F5`
3. **Navigate:** Employee ? Create Request
4. **Test:** Fill form and submit

**Result:** Request will be created successfully ?

---

## Verify Columns Exist

If you want to verify before restarting app:

```sql
-- Run this query to check:
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
AND COLUMN_NAME IN ('CancellationReason', 'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo', 'WithdrawnAt');
```

**Expected Result:** 5 rows returned with all columns

---

## ?? Missing Columns

| Column | Type | Nullable |
|--------|------|----------|
| CancellationReason | NVARCHAR(500) | Yes |
| CancellationRequestedAt | DATETIME2 | Yes |
| CancelledAt | DATETIME2 | Yes |
| CancelledByEmployeeNo | INT | Yes |
| WithdrawnAt | DATETIME2 | Yes |

---

## ? Status

- ? SQL Script: Ready (`CORRECTED_ADD_COLUMNS.sql`)
- ? Code: Already correct
- ? Build: Successful
- ? **Action:** Execute SQL script now

**Time to fix:** 2 minutes
