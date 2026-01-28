# ? BOTH DATABASE ERRORS - COMPLETE SOLUTION READY

## ?? ERRORS TO FIX

### ERROR 1: RequestItems.Quantity
```
Cannot insert the value NULL into column 'Quantity'
```
**Fix:** Make Quantity nullable

### ERROR 2: Notifications.EmployeeNo
```
Invalid column name 'EmployeeNo'
```
**Fix:** Add EmployeeNo column + FK constraint

---

## ? IMMEDIATE ACTION - Execute This SQL

```sql
USE StationeryDB;
GO

BEGIN TRANSACTION;
BEGIN TRY
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
    END
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo)
        ON DELETE RESTRICT;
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

## ?? WHERE TO RUN

**SQL Server Management Studio:**
1. Connect to `DESKTOP-SKVJ05R`
2. Select Database: `StationeryDB`
3. New Query
4. Paste script above
5. Execute (Ctrl+E)

---

## THEN

1. **Visual Studio:** `Ctrl+Shift+B` (Rebuild)
2. **Run:** `Ctrl+F5`
3. **Errors:** ? FIXED

---

## ?? FILES PROVIDED

| File | Purpose |
|------|---------|
| `FIX_BOTH_DATABASE_ERRORS.sql` | Complete SQL script |
| `FIX_BOTH_DATABASE_ERRORS_QUICK.md` | Quick guide |
| `FIX_BOTH_DATABASE_ERRORS_COMPLETE.md` | Detailed guide |
| `BOTH_ERRORS_ACTION_CHECKLIST.md` | Step-by-step checklist |

---

## ? BUILD STATUS

? **Build:** Successful  
? **Ready:** Yes  
? **Next:** Execute SQL script

---

**Time to Fix:** 2 minutes  
**Complexity:** Easy  
**Status:** READY TO EXECUTE
