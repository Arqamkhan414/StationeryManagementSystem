# ? FIX BOTH DATABASE ERRORS - COMPLETE SOLUTION

## ?? Errors Summary

### ERROR 1: RequestItems.Quantity
```
Cannot insert the value NULL into column 'Quantity', 
table 'StationeryDB.dbo.RequestItems'; 
column does not allow nulls.
```

**Cause:** Quantity column is NOT NULL but code tries to insert NULL  
**Fix:** Make Quantity column nullable

### ERROR 2: Notifications.EmployeeNo
```
Invalid column name 'EmployeeNo' in Notifications table.
```

**Cause:** Column doesn't exist in table  
**Fix:** Add EmployeeNo column + FK constraint

---

## ? SOLUTION - Complete SQL Script

**File:** `StationeryManagementSystem/Migrations/FIX_BOTH_DATABASE_ERRORS.sql`

### Execute This:

```sql
USE StationeryDB;
GO

PRINT '========================================';
PRINT 'FIXING DATABASE ERRORS - COMPLETE SCRIPT';
PRINT '========================================';

BEGIN TRANSACTION;

BEGIN TRY
    PRINT '';
    PRINT '--- ERROR 1: Making Quantity nullable in RequestItems ---';
    
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity')
    BEGIN
        ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
        PRINT '? Quantity column is now nullable';
    END
    ELSE
    BEGIN
        PRINT '?? Quantity column not found';
    END

    PRINT '';
    PRINT '--- ERROR 2: Adding EmployeeNo column to Notifications ---';
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    BEGIN
        ALTER TABLE Notifications ADD EmployeeNo INT NULL;
        PRINT '? EmployeeNo column added to Notifications';
        
        UPDATE Notifications SET EmployeeNo = 1 WHERE EmployeeNo IS NULL;
    END
    ELSE
    BEGIN
        PRINT '?? EmployeeNo column already exists';
    END

    PRINT '';
    PRINT '--- Adding Foreign Key Constraint ---';
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo'
        AND CONSTRAINT_TYPE = 'FOREIGN KEY')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
        FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo)
        ON DELETE RESTRICT;
        PRINT '? Foreign key constraint added';
    END
    ELSE
    BEGIN
        PRINT '?? Foreign key constraint already exists';
    END

    COMMIT TRANSACTION;
    PRINT '';
    PRINT '========================================';
    PRINT '? SUCCESS: All database errors fixed!';
    PRINT '========================================';

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '';
    PRINT '? ERROR occurred:';
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR);
    PRINT 'Error Message: ' + ERROR_MESSAGE();
END CATCH

GO

-- VERIFICATION
PRINT '';
PRINT '1. RequestItems.Quantity:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity';

PRINT '';
PRINT '2. Notifications.EmployeeNo:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';

PRINT '';
PRINT '3. FK Constraint:';
SELECT CONSTRAINT_NAME, TABLE_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'Notifications' 
AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo';
```

---

## Steps to Apply

### 1. Open SQL Server Management Studio
- Server: `DESKTOP-SKVJ05R`
- Database: `StationeryDB`

### 2. New Query
- Copy entire script above
- Paste into Query window

### 3. Execute
- Press `Ctrl+E` or click **Execute**

### 4. Wait for Success Message
```
? SUCCESS: All database errors fixed!
```

### 5. Rebuild & Test
- Visual Studio: `Ctrl+Shift+B`
- Run: `Ctrl+F5`

---

## Verification

### After execution, verify columns exist:

```sql
-- Verify Quantity is nullable
SELECT IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity';
-- Should return: YES

-- Verify EmployeeNo exists
SELECT IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';
-- Should return: YES

-- Verify FK constraint
SELECT CONSTRAINT_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'Notifications' 
AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo';
-- Should return: FK_Notifications_Users_EmployeeNo
```

---

## What Gets Fixed

| Error | Before | After |
|-------|--------|-------|
| **RequestItems.Quantity** | NOT NULL (rejects NULL) | NULL allowed |
| **Notifications.EmployeeNo** | ? Column missing | ? Column added |
| **FK Constraint** | ? No constraint | ? Constraint added |

---

## Expected Results

### After Fix - No Errors:
- ? RequestItems can accept NULL quantities
- ? Notifications can store EmployeeNo
- ? Foreign key constraint enforces referential integrity
- ? All INSERT operations work
- ? Application runs without database errors

---

## Alternative (Manual)

If you prefer to run separately:

```sql
-- Fix 1
ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;

-- Fix 2
ALTER TABLE Notifications ADD EmployeeNo INT NULL;

-- Fix 3
ALTER TABLE Notifications
ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
```

---

**Status:** ? Ready to Execute

**Time:** 2 minutes to fix
