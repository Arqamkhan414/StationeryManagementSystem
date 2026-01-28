# ? INVALID COLUMN 'EMPLOYEENO' ERROR - FIXED

## Error
```
Msg 207, Level 16, State 1, Line 15
Invalid column name 'EmployeeNo'.
```

## Root Cause
Notifications table doesn't have EmployeeNo column - it needs to be ADDED first

---

## ? FINAL CORRECTED SCRIPT

### Execute This Now:

```sql
USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- Fix 1: Make Quantity nullable in RequestItems
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity column is now nullable';
    
    -- Fix 2: Add EmployeeNo column to Notifications
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added';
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

---

## Then

1. **Rebuild:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`
3. **Test:** All errors gone ?

---

## Files Provided

? `FIX_BOTH_ERRORS_FINAL_CORRECTED.sql` - Complete script  
? `VERIFY_NOTIFICATIONS_SCHEMA.sql` - Verify schema  
? `FIX_NOTIFICATIONS_EMPLOYEENO_COLUMN.md` - Quick guide

---

**Status:** ? **Ready to execute** - **2 minutes to fix all errors**
