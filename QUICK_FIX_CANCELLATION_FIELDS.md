# ? QUICK FIX - 30 SECONDS

## ?? One Command Fix

**In Visual Studio Package Manager Console:**

```powershell
Update-Database
```

**That's it!** ?

---

## If That Doesn't Work

**In SQL Server Management Studio:**

```sql
USE StationeryDB;
GO

ALTER TABLE StationeryRequests
ADD 
    CancellationReason NVARCHAR(500) NULL,
    CancellationRequestedAt DATETIME2 NULL,
    CancelledAt DATETIME2 NULL,
    CancelledByEmployeeNo INT NULL,
    WithdrawnAt DATETIME2 NULL;

ALTER TABLE StationeryRequests
ADD CONSTRAINT FK_StationeryRequests_Users_CancelledByEmployeeNo 
FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo)
ON DELETE RESTRICT;
```

---

## ? Verify

```sql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests' 
AND COLUMN_NAME IN ('WithdrawnAt', 'CancellationReason', 
    'CancellationRequestedAt', 'CancelledAt', 'CancelledByEmployeeNo');
```

**Result should be: 5** ?

---

## Done! ??

Rebuild and run application - error will be gone!
