# ? ALL DATABASE ERRORS - FINAL SOLUTION (SEPARATE BATCHES)

## Error
```
Msg 207, Level 16, State 1, Line 19
Invalid column name 'EmployeeNo'.
```

## Root Cause
Trying to UPDATE a column in same batch before it's created. Need to separate batches.

---

## ? EXECUTE THIS CORRECTED SCRIPT

### In SQL Server Management Studio:

**Copy entire script below and execute all at once:**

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

### Steps:
1. Copy entire script
2. Paste in SQL Server Management Studio
3. Execute (Ctrl+E)
4. Expected: 4 batches execute successfully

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

## Then

1. **Rebuild:** `Ctrl+Shift+B`
2. **Run:** `Ctrl+F5`
3. **All Errors:** ? FIXED

---

## File
`StationeryManagementSystem/Migrations/FIX_ALL_ERRORS_SEPARATE_BATCHES.sql`

---

**Status:** ? Ready - Execute now
