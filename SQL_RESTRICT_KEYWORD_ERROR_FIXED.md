# ? SQL SYNTAX ERROR FIXED - RESTRICT KEYWORD REMOVED

## Error You Got
```
Msg 156, Level 15, State 1, Line 25
Incorrect syntax near the keyword 'RESTRICT'.
```

## Problem
SQL Server doesn't accept `ON DELETE RESTRICT` in this context. Solution: Remove it.

---

## ? CORRECTED SCRIPT - EXECUTE THIS NOW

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
        PRINT '? EmployeeNo column added to Notifications';
    END
    
    -- Fix 3: Add FK constraint (NO RESTRICT keyword)
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
        PRINT '? Foreign key constraint added';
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
4. Expected: `? SUCCESS: Both errors fixed!`

---

## Then

1. **Visual Studio:** `Ctrl+Shift+B` (Rebuild)
2. **Run:** `Ctrl+F5`
3. **Errors:** ? GONE

---

## What Changed
? `ON DELETE RESTRICT` removed  
? Simple `FOREIGN KEY` constraint used  
? Works with SQL Server

---

**File:** `StationeryManagementSystem/Migrations/FIX_BOTH_ERRORS_CORRECTED.sql`
