# ? IMMEDIATE FIX - EXECUTE NOW

## Error Currently Happening
```
SqlException: Invalid column name 'CancellationReason', 'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo', 'WithdrawnAt'
```

## Root Cause
Database table `StationeryRequests` is missing 5 columns that the application code queries.

---

## EXECUTE THIS IMMEDIATELY

### Step 1: Open SQL Server Management Studio

### Step 2: Connect to Server
- Server: `DESKTOP-SKVJ05R`
- Database: `StationeryDB`

### Step 3: Copy-Paste This SQL Script

```sql
USE StationeryDB;
GO

PRINT '========================================';
PRINT 'ADDING MISSING COLUMNS - IMMEDIATE FIX';
PRINT '========================================';

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. CancellationReason
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancellationReason NVARCHAR(500) NULL;
        PRINT 'OK: Added CancellationReason';
    END

    -- 2. CancellationRequestedAt
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancellationRequestedAt DATETIME2 NULL;
        PRINT 'OK: Added CancellationRequestedAt';
    END

    -- 3. CancelledAt
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancelledAt DATETIME2 NULL;
        PRINT 'OK: Added CancelledAt';
    END

    -- 4. CancelledByEmployeeNo
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD CancelledByEmployeeNo INT NULL;
        PRINT 'OK: Added CancelledByEmployeeNo';
    END

    -- 5. WithdrawnAt
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
    BEGIN
        ALTER TABLE StationeryRequests 
        ADD WithdrawnAt DATETIME2 NULL;
        PRINT 'OK: Added WithdrawnAt';
    END

    -- 6. Add FK constraint if not exists
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE CONSTRAINT_NAME = 'FK_StationeryRequests_Users_CancelledByEmployeeNo')
    BEGIN
        ALTER TABLE StationeryRequests
        ADD CONSTRAINT FK_StationeryRequests_Users_CancelledByEmployeeNo 
        FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo)
        ON DELETE RESTRICT;
        PRINT 'OK: Added FK constraint';
    END

    COMMIT TRANSACTION;
    PRINT 'SUCCESS: All columns added successfully';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
END CATCH

GO

-- Verify
PRINT '';
PRINT 'VERIFICATION:';
SELECT COUNT(*) as ColumnCount FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
AND COLUMN_NAME IN ('CancellationReason', 'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo', 'WithdrawnAt');
GO
```

### Step 4: Execute Query
Press `Ctrl+E` or click **Execute**

### Step 5: Verify Output
```
SUCCESS: All columns added successfully

VERIFICATION:
ColumnCount: 5
```

---

## After Executing SQL

1. **Rebuild Solution:** `Ctrl+Shift+B`
2. **Run Application:** `Ctrl+F5`
3. **Navigate to Admin Requests** - Should work ?
4. **Test Employee Create Request** - Should work ?

---

## Files Prepared

- `EXECUTE_IMMEDIATELY.sql` - Ready to run
- `ADD_CANCELLATION_FIELDS.sql` - Alternative script
- Migration file: `20250120_AddMissingCancellationColumns.cs`

---

**Error will be fixed in 30 seconds!** ?
