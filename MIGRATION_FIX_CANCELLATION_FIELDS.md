# FIX: Missing Columns in StationeryRequests Table

## ?? Problem
```
Error: Invalid column name 'CancellationReason'
Error: Invalid column name 'CancellationRequestedAt'
Error: Invalid column name 'CancelledAt'
Error: Invalid column name 'CancelledByEmployeeNo'
Error: Invalid column name 'WithdrawnAt'
```

**Cause:** Model has these columns but database table doesn't

---

## ? Solution - 3 Options

### **OPTION 1: Using EF Core Migration (Recommended)**

#### Step 1: Open Package Manager Console
```
Visual Studio ? Tools ? NuGet Package Manager ? Package Manager Console
```

#### Step 2: Run this command
```powershell
Update-Database
```

**Expected Output:**
```
Applying migration '20250120_AddCancellationFieldsToStationeryRequests'...
Done.
```

#### Step 3: Verify
```powershell
# In Package Manager Console
Get-Migrations
```

---

### **OPTION 2: Manual SQL (If migrations don't work)**

#### In SQL Server Management Studio:

```sql
-- Copy-paste this entire script and run:

USE StationeryDB;
GO

ALTER TABLE StationeryRequests
ADD 
    CancellationReason NVARCHAR(500) NULL,
    CancellationRequestedAt DATETIME2 NULL,
    CancelledAt DATETIME2 NULL,
    CancelledByEmployeeNo INT NULL,
    WithdrawnAt DATETIME2 NULL;

-- Add foreign key constraint
ALTER TABLE StationeryRequests
ADD CONSTRAINT FK_StationeryRequests_Users_CancelledByEmployeeNo 
FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo)
ON DELETE RESTRICT;

-- Verify
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
ORDER BY ORDINAL_POSITION;
```

**Expected Result:** All 5 new columns appear in the query result

---

### **OPTION 3: Using Script File**

1. Open SQL Server Management Studio
2. File ? Open ? Open File
3. Navigate to: `StationeryManagementSystem/Migrations/ADD_CANCELLATION_FIELDS.sql`
4. Execute the script
5. Done ?

---

## ?? Verify Database Schema

After applying migration, run this query:

```sql
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests'
ORDER BY ORDINAL_POSITION;
```

**Expected Result:**

```
COLUMN_NAME                 DATA_TYPE    IS_NULLABLE
??????????????????????????????????????????????????
RequestId                   int          NO
EmployeeNo                  int          NO
TotalAmount                 decimal      YES
Status                      nvarchar     NO
CreatedAt                   datetime     NO
ApprovedByEmployeeNo        int          YES
ApprovedAt                  datetime2    YES
RejectionReason             nvarchar     YES
WithdrawnAt                 datetime2    YES        ? NEW
CancellationRequestedAt     datetime2    YES        ? NEW
CancellationReason          nvarchar     YES        ? NEW
CancelledAt                 datetime2    YES        ? NEW
CancelledByEmployeeNo       int          YES        ? NEW
```

---

## ? After Migration

1. **Rebuild solution:** `Ctrl+Shift+B`
2. **Run application:** `Ctrl+F5`
3. **Test request creation** - Should work without errors
4. **Test request withdrawal** - Should work
5. **Test request cancellation** - Should work

---

## ?? What Was Added

| Column | Type | Nullable | Purpose |
|--------|------|----------|---------|
| CancellationReason | NVARCHAR(500) | Yes | Reason for cancellation |
| CancellationRequestedAt | DATETIME2 | Yes | When cancellation was requested |
| CancelledAt | DATETIME2 | Yes | When cancellation was approved |
| CancelledByEmployeeNo | INT | Yes | Who approved the cancellation |
| WithdrawnAt | DATETIME2 | Yes | When request was withdrawn |

---

## ?? Troubleshooting

### If `Update-Database` says migration already exists:
```powershell
# Remove the pending migration
Remove-Migration

# Re-add it
Add-Migration AddCancellationFieldsToStationeryRequests
Update-Database
```

### If you get "Table already has these columns":
```sql
-- Verify columns exist
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests' 
  AND COLUMN_NAME IN ('WithdrawnAt', 'CancellationReason', 
      'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo');

-- Result should be 5 - if yes, migration already applied
```

### If migration fails completely:
```
Option 1: Use SQL script (Option 2 above)
Option 2: Drop database and recreate:
   Drop-Database -Confirm:$false
   Update-Database
```

---

## ? Build Status

```
? Build: SUCCESSFUL
? Migration: CREATED
? SQL Script: READY
? Status: READY TO DEPLOY
```

---

**Choose Option 1 (EF Migration) - it's the most reliable!**
