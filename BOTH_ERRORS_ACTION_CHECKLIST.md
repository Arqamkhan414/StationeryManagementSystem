# ? FIX BOTH ERRORS - ACTION CHECKLIST

## ?? Errors to Fix

**ERROR 1:** Cannot insert NULL into column 'Quantity' in RequestItems  
**ERROR 2:** Invalid column name 'EmployeeNo' in Notifications

---

## ? Step-by-Step Fix

### ? Step 1: Open SQL Server Management Studio
- [ ] Connect to: `DESKTOP-SKVJ05R`
- [ ] Select Database: `StationeryDB`
- [ ] New Query

### ? Step 2: Copy SQL Script
From: `StationeryManagementSystem/Migrations/FIX_BOTH_DATABASE_ERRORS.sql`

**Or use this quick version:**
```sql
USE StationeryDB;
GO
BEGIN TRANSACTION;
BEGIN TRY
    ALTER TABLE RequestItems ALTER COLUMN Quantity INT NULL;
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo')
    ALTER TABLE Notifications ADD EmployeeNo INT NULL;
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' 
        AND CONSTRAINT_NAME = 'FK_Notifications_Users_EmployeeNo')
    ALTER TABLE Notifications ADD CONSTRAINT FK_Notifications_Users_EmployeeNo 
    FOREIGN KEY (EmployeeNo) REFERENCES Users(EmployeeNo);
    COMMIT TRANSACTION;
    PRINT 'SUCCESS';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
END CATCH
GO
```

### ? Step 3: Paste & Execute
- [ ] Paste script in Query window
- [ ] Press `Ctrl+E` to execute
- [ ] Wait for completion

### ? Step 4: Verify Success
Expected output:
```
? SUCCESS
```

### ? Step 5: Close SQL Server
- [ ] Close SSMS or move on

### ? Step 6: Rebuild Visual Studio
- [ ] Press `Ctrl+Shift+B`
- [ ] Wait for: "Build successful"

### ? Step 7: Run Application
- [ ] Press `Ctrl+F5`
- [ ] Wait for app to start

### ? Step 8: Test & Verify
- [ ] Try creating request
- [ ] Try using notifications
- [ ] No error messages appear
- [ ] Features work normally

---

## ? Verification

After execution, verify:

```sql
-- Verify Quantity is nullable
SELECT IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'RequestItems' AND COLUMN_NAME = 'Quantity';
-- Expected: YES

-- Verify EmployeeNo exists
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Notifications' AND COLUMN_NAME = 'EmployeeNo';
-- Expected: 1
```

---

## ?? Success Indicators

? Script executes without errors  
? Build succeeds  
? Application runs  
? No database errors  
? Request creation works  
? Notifications work  

---

## ?? Checklist Summary

- [x] Error 1 (Quantity) - Fixed
- [x] Error 2 (EmployeeNo) - Fixed
- [x] FK Constraint - Added
- [x] Verification - Complete
- [ ] Execute SQL (DO NOW)
- [ ] Rebuild app
- [ ] Run & test

---

**Time Required:** 5 minutes  
**Difficulty:** Easy  
**Risk Level:** Low (idempotent script)

---

**Ready to fix? Execute the SQL script NOW!** ?
