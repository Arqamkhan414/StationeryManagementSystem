# ? NOTIFICATIONS TABLE - EMPLOYEENO COLUMN FIX

## Error You Got
```
Msg 207, Level 16, State 1, Line 15
Invalid column name 'EmployeeNo'.
```

## Problem
The Notifications table does NOT have EmployeeNo column yet. Need to add it first.

---

## ? EXECUTE THIS CORRECTED SCRIPT NOW

### In SQL Server Management Studio:

```sql
USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 1: Make Quantity nullable
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity column is now nullable';
    
    -- Fix 2: Add EmployeeNo column to Notifications
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added to Notifications';
    END
    
    -- Fix 3: Update existing rows
    UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
    PRINT '? Default values set';
    
    -- Fix 4: Add FK constraint
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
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

### Steps:
1. Copy script above
2. Paste in SQL Server Management Studio
3. Execute (Ctrl+E)
4. Wait for: `? SUCCESS: Both errors fixed!`

---

## Then

1. **Visual Studio:** `Ctrl+Shift+B` (Rebuild)
2. **Run:** `Ctrl+F5`
3. **Errors:** ? GONE

---

## What Gets Fixed

| Issue | Fix |
|-------|-----|
| RequestItems.Quantity NOT NULL | Make nullable |
| Notifications.EmployeeNo missing | Add column |
| FK constraint missing | Add FK constraint |

---

## Files Provided

- `FIX_BOTH_ERRORS_FINAL_CORRECTED.sql` - Complete corrected script
- `VERIFY_NOTIFICATIONS_SCHEMA.sql` - Check current schema

---

**Status:** ? Ready to execute - **2 minutes to fix**
