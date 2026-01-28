# ? BOTH DATABASE ERRORS - FINAL CORRECTED SOLUTION

## ? Error You Got
```
Msg 156, Level 15, State 1, Line 25
Incorrect syntax near the keyword 'RESTRICT'.
```

## ? Solution: Remove RESTRICT Keyword

### Execute This Corrected Script:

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
    
    -- Fix 3: Add FK constraint (WITHOUT RESTRICT)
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

---

## Where to Run

**SQL Server Management Studio:**
1. Select Database: `StationeryDB`
2. New Query
3. Paste script
4. Execute (Ctrl+E)

---

## Expected Output
```
? Quantity column is now nullable
? EmployeeNo column added
? FK constraint added
? SUCCESS: Both errors fixed!
```

---

## Then

1. **Rebuild:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`

---

## Files
- `FIX_BOTH_ERRORS_CORRECTED.sql` - Corrected script
- `SQL_RESTRICT_KEYWORD_ERROR_FIXED.md` - This guide

---

**Ready to execute!** ?
