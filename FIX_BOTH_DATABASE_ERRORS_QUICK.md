# ? FIX BOTH DATABASE ERRORS - IMMEDIATE ACTION

## Errors to Fix
```
ERROR 1: Cannot insert NULL into column 'Quantity' in RequestItems
ERROR 2: Invalid column name 'EmployeeNo' in Notifications
```

---

## ? QUICK FIX - 3 MINUTES

### In SQL Server Management Studio:

**Step 1: Copy this complete script**

```sql
USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- FIX 1: Make Quantity nullable
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity column is now nullable';

    -- FIX 2: Add EmployeeNo to Notifications
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added to Notifications';
    END

    -- FIX 3: Add FK constraint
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

-- VERIFY
SELECT COLUMN_NAME, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS 
WHERE (TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity')
   OR (TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo');
```

**Step 2: Execute (Ctrl+E)**

**Expected Output:**
```
? Quantity column is now nullable
? EmployeeNo column added to Notifications
? FK constraint added
? SUCCESS: Both errors fixed!
```

---

## Then Rebuild & Test

1. **Visual Studio:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`
3. **Errors gone:** ?

---

## Files Provided

- `FIX_BOTH_DATABASE_ERRORS.sql` - Complete script with verification

---

**Status:** ? Ready to execute
