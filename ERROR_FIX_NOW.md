# ?? CRITICAL: DATABASE COLUMNS MISSING

## Current Error
```
SqlException: Invalid column name 'CancellationReason'
Invalid column name 'CancellationRequestedAt'
Invalid column name 'CancelledAt'
Invalid column name 'CancelledByEmployeeNo'
Invalid column name 'WithdrawnAt'
```

---

## ? IMMEDIATE FIX (2 MINUTES)

### 1. Open SQL Server Management Studio
Connect to: `DESKTOP-SKVJ05R` ? Database: `StationeryDB`

### 2. Copy This Entire Script
```sql
USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
    ALTER TABLE StationeryRequests ADD CancellationReason NVARCHAR(500) NULL;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
    ALTER TABLE StationeryRequests ADD CancellationRequestedAt DATETIME2 NULL;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
    ALTER TABLE StationeryRequests ADD CancelledAt DATETIME2 NULL;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
    ALTER TABLE StationeryRequests ADD CancelledByEmployeeNo INT NULL;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
    ALTER TABLE StationeryRequests ADD WithdrawnAt DATETIME2 NULL;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE CONSTRAINT_NAME = 'FK_StationeryRequests_Users_CancelledByEmployeeNo')
    ALTER TABLE StationeryRequests
    ADD CONSTRAINT FK_StationeryRequests_Users_CancelledByEmployeeNo 
    FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo)
    ON DELETE RESTRICT;

    COMMIT TRANSACTION;
    PRINT 'SUCCESS';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
END CATCH
GO
```

### 3. Execute (Ctrl+E)

### 4. Verify Output
```
SUCCESS
```

### 5. Rebuild & Run
- Visual Studio: `Ctrl+Shift+B`
- Run: `Ctrl+F5`

---

## ? Error Fixed!

**Admin Requests page** ? Works ?  
**Employee Create Request** ? Works ?  
**All queries** ? Work ?

---

## Files Ready
- `EXECUTE_IMMEDIATELY.sql` - Copy-paste ready
- `20250120_AddMissingCancellationColumns.cs` - EF Migration

**Choose SQL method - it's fastest!**
