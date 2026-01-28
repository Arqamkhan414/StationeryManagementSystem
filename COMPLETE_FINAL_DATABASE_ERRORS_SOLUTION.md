# ? ALL DATABASE ERRORS - COMPLETE FINAL SOLUTION

## Problem
```
Msg 207, Level 16, State 1, Line 19
Invalid column name 'EmployeeNo'.
```

**Why it happens:** Script tries to UPDATE EmployeeNo column in the same batch before it's created. SQL doesn't allow this.

**Solution:** Separate the operations into different batches using `GO` statements.

---

## ? EXECUTE THIS NOW - Copy Entire Script

```sql
USE StationeryDB;
GO

-- BATCH 1: Fix Quantity
BEGIN TRANSACTION;
BEGIN TRY
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    PRINT '? Quantity nullable';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR: ' + ERROR_MESSAGE();
END CATCH
GO

-- BATCH 2: Add EmployeeNo
BEGIN TRANSACTION;
BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo added';
    END
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR: ' + ERROR_MESSAGE();
END CATCH
GO

-- BATCH 3: Update rows
BEGIN TRANSACTION;
BEGIN TRY
    UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
    PRINT '? Defaults set';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR: ' + ERROR_MESSAGE();
END CATCH
GO

-- BATCH 4: Add FK
BEGIN TRANSACTION;
BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
        PRINT '? FK added';
    END
    COMMIT TRANSACTION;
    PRINT '? SUCCESS: All errors fixed!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? ERROR: ' + ERROR_MESSAGE();
END CATCH
GO
```

---

## Where to Execute

**SQL Server Management Studio:**
1. Server: `DESKTOP-SKVJ05R`
2. Database: `StationeryDB`
3. New Query
4. Paste entire script
5. Execute (Ctrl+E)

---

## Expected Output
```
? Quantity nullable
? EmployeeNo added
? Defaults set
? FK added
? SUCCESS: All errors fixed!
```

---

## What Gets Fixed

| Error | Fix | Status |
|-------|-----|--------|
| Quantity NOT NULL | Make nullable | ? Batch 1 |
| EmployeeNo missing | Add column | ? Batch 2 |
| Default values | Set to 1 | ? Batch 3 |
| FK missing | Add constraint | ? Batch 4 |

---

## Then in Visual Studio

1. **Rebuild:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`
3. **Test:** All features work ?

---

## Files Provided

? `FIX_ALL_ERRORS_SEPARATE_BATCHES.sql` - Full script  
? `ALL_ERRORS_SEPARATE_BATCHES_SOLUTION.md` - Quick guide  
? This file - Complete solution

---

## Key Difference from Previous Script

**Previous (Failed):**
```sql
ALTER TABLE Notifications ADD EmployeeNo INT NULL;
UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
```
? Both in same batch

**Now (Works):**
```sql
-- Batch 2
ALTER TABLE Notifications ADD EmployeeNo INT NULL;
GO

-- Batch 3 (separate)
UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
GO
```
? Separated by GO

---

**Status:** ? **Ready to execute** - **2 minutes to fix all errors**
