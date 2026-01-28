# ? MIGRATION READY TO APPLY

**Migration File:** `20250120_AddMissingCancellationColumns.cs`

**Columns Added:**
- CancellationReason (nvarchar(500), nullable)
- CancellationRequestedAt (datetime2, nullable)
- CancelledAt (datetime2, nullable)
- CancelledByEmployeeNo (int, nullable)
- WithdrawnAt (datetime2, nullable)

**Foreign Key Added:**
- FK_StationeryRequests_Users_CancelledByEmployeeNo ? Users(EmployeeNo)

---

## APPLY MIGRATION

### In Visual Studio Package Manager Console:
```powershell
Update-Database
```

### Or via SQL Script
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

## BUILD STATUS
? Build: SUCCESSFUL
? Migration: CREATED & READY
? Model: VERIFIED
? DbContext: VERIFIED
? RequestService: VERIFIED

---

## AFTER APPLYING MIGRATION

1. Rebuild: `Ctrl+Shift+B`
2. Run: `Ctrl+F5`
3. Test Admin Requests page
4. Test Employee Create Request

**Error will be resolved.** ?
