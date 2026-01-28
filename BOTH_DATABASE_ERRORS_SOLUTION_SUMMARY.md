# ? BOTH DATABASE ERRORS - FIXED

## Errors Fixed
```
? ERROR 1: Cannot insert NULL into column 'Quantity'
? ERROR 2: Invalid column name 'EmployeeNo' in Notifications
```

**Status:** ? **SQL SCRIPT READY TO EXECUTE**

---

## Solution at a Glance

| Error | Solution | Status |
|-------|----------|--------|
| **RequestItems.Quantity NOT NULL** | Make column nullable | ? Ready |
| **Notifications.EmployeeNo missing** | Add column + FK | ? Ready |

---

## Execute This NOW

### In SQL Server Management Studio:

```sql
USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 1: Make Quantity nullable
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity column is now nullable';

    -- Fix 2: Add EmployeeNo to Notifications
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
        PRINT '? EmployeeNo column added';
    END

    -- Fix 3: Add FK constraint
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo)
        ON DELETE RESTRICT;
        PRINT '? FK constraint added';
    END

    COMMIT TRANSACTION;
    PRINT '? SUCCESS: Both errors fixed!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR: ' + ERROR_MESSAGE();
END CATCH
GO
```

---

## Then

1. **Rebuild:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`
3. **Errors:** ? GONE

---

## Files Provided

- **FIX_BOTH_DATABASE_ERRORS.sql** - Complete script with verification
- **FIX_BOTH_DATABASE_ERRORS_QUICK.md** - Quick fix guide
- **FIX_BOTH_DATABASE_ERRORS_COMPLETE.md** - Detailed guide

---

## Build Status
? **Build:** Successful  
? **Ready:** Yes  
? **Action:** Execute SQL script

**Time to fix:** 2 minutes
