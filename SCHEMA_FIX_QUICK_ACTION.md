# FIX DATABASE SCHEMA - QUICK ACTION GUIDE

## ? **ONE-MINUTE FIX**

### **Step 1: Apply Migration**

In Visual Studio:
```
Tools ? NuGet Package Manager ? Package Manager Console

Copy-paste and run:
Update-Database
```

**Expected Output:**
```
Applying migration '20250120_AddMissingColumnsAndFKToRequests'...
Done.
```

### **Step 2: Verify**

```sql
-- Copy-paste in SQL Server Management Studio:
SELECT COUNT(*) as ColumnCount 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests' 
  AND COLUMN_NAME IN ('WithdrawnAt', 'CancellationRequestedAt', 
      'CancelledAt', 'CancelledByEmployeeNo', 'CancellationReason');
```

**Expected Result:** `5`

### **Step 3: Test**

1. Rebuild solution: `Ctrl+Shift+B`
2. Start app: `Ctrl+F5`
3. Admin panel: Navigate to Requests ? Should work ?
4. Employee panel: Create request ? Should work ?

---

## ?? **WHAT WAS FIXED**

? Added 5 missing columns to StationeryRequests table  
? Added FK constraint for CancelledBy  
? All columns nullable (no data loss)  
? Migration is idempotent (safe to run multiple times)  

---

## ?? **VERIFICATION CHECKLIST**

After running `Update-Database`:
- [ ] Package Manager Console shows "Done" with no errors
- [ ] Admin ? Requests page opens without error
- [ ] Employee ? Create Request works without error
- [ ] No "Invalid column name" SqlException appears
- [ ] Database schema matches code model

---

**That's it! Your database is now synced with the code!** ?
