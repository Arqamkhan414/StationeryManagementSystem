# ? SQL ERROR CORRECTED - EXECUTE NOW

## Problem Fixed
```
? Msg 156, Level 15, State 1
   Incorrect syntax near the keyword 'RESTRICT'
```

## Solution
Corrected SQL script prepared: `CORRECTED_ADD_COLUMNS.sql`

---

## EXECUTE THIS SCRIPT NOW

**File:** `StationeryManagementSystem/Migrations/CORRECTED_ADD_COLUMNS.sql`

**Or copy-paste directly:**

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

    COMMIT TRANSACTION;
    PRINT 'SUCCESS: All columns added!';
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
END
GO

SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
AND COLUMN_NAME IN ('CancellationReason', 'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo', 'WithdrawnAt')
ORDER BY COLUMN_NAME;
```

**In SQL Server Management Studio:**
1. New Query
2. Paste script above
3. Execute (Ctrl+E)
4. Expected: `SUCCESS: All columns added!`

---

## Then in Visual Studio

1. Rebuild: `Ctrl+Shift+B`
2. Run: `Ctrl+F5`
3. Test Admin ? Requests

**Error Fixed!** ?
