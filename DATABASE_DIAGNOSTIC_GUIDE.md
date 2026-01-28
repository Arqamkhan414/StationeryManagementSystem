# DATABASE DIAGNOSTIC GUIDE - COMPLETE

## ?? **DATABASE TROUBLESHOOTING CHECKLIST**

Now that logging is in place, use this guide to diagnose database issues.

---

## **STEP 1: CHECK CONNECTION STRING**

### Location
File: `appsettings.json`

### Current Configuration
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-SKVJ05R;Database=StationeryDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Verify Components
- ? **Server**: DESKTOP-SKVJ05R (your local server)
- ? **Database**: StationeryDB
- ? **Authentication**: Trusted Connection (Windows Auth)
- ? **Trust**: TrustServerCertificate=True

### Test Connection
```sql
-- In SQL Server Management Studio
-- Run this query to verify database exists
SELECT DATABASE_ID, NAME FROM sys.databases WHERE NAME = 'StationeryDB';
```

**Expected Result:** Database ID and name returned

---

## **STEP 2: VERIFY TABLES EXIST**

### Run This SQL
```sql
-- Check all required tables
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME IN ('Users', 'StationeryItems', 'StationeryRequests', 'RequestItems', 'Notifications', 'RoleThresholds')
ORDER BY TABLE_NAME;
```

**Expected Result:**
```
TABLE_NAME
??????????????????
Notifications
RequestItems
RoleThresholds
StationeryItems
StationeryRequests
Users
```

---

## **STEP 3: CHECK FOREIGN KEYS**

### Run This SQL
```sql
-- List all foreign keys
SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ParentTable,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable,
    fk.delete_referential_action_desc AS OnDelete,
    fk.update_referential_action_desc AS OnUpdate
FROM sys.foreign_keys fk
ORDER BY OBJECT_NAME(fk.parent_object_id);
```

**Expected Result:** All FK relationships listed

---

## **STEP 4: VERIFY TEST DATA**

### Check Employee Exists
```sql
SELECT EmployeeNo, Name, Email, Role, IsActive 
FROM Users 
WHERE EmployeeNo = 1003;
```

**Expected Result:**
```
EmployeeNo  Name        Email           Role        IsActive
???????????????????????????????????????????????????????????
1003        [Name]      [Email]         Employee    1
```

### Check Stationery Item Exists
```sql
SELECT ItemId, ItemName, AvailableQuantity, UnitPrice, IsActive 
FROM StationeryItems 
WHERE ItemId = 1;
```

**Expected Result:** Item with available quantity > 0

### Check Role Threshold
```sql
SELECT Role, MaxAmount, CreatedAt 
FROM RoleThresholds 
WHERE Role = 'Employee';
```

**Expected Result:** Threshold amount for Employee role

---

## **STEP 5: READ ERROR LOGS**

When an error occurs, check the logs:

### Example: Foreign Key Error
```
[DbContext] ? DbUpdateException - Database Update Failed
Exception Message: The INSERT, UPDATE, or DELETE statement conflicted with a FOREIGN KEY constraint...
SQL Exception: SqlException #547
Entity in Error State:
  Type: StationeryRequest
  State: Added
  Key: RequestId=0
  Properties:
    EmployeeNo: 9999
    ItemId: 1
    Status: Pending
```

**What to do:** EmployeeNo 9999 doesn't exist. Use valid EmployeeNo.

### Example: Connection Error
```
[DbContext] ? UNEXPECTED ERROR in SaveChangesAsync
Exception Type: System.Data.SqlClient.SqlException
Message: Timeout expired. The timeout period elapsed...
```

**What to do:** Check if SQL Server is running, check network connection.

---

## **STEP 6: COMMON ISSUES & FIXES**

### **Issue 1: "FOREIGN KEY constraint violation" (Error #547)**

#### Cause
Referenced employee/item doesn't exist

#### Check
```sql
-- Check if employee exists
SELECT COUNT(*) FROM Users WHERE EmployeeNo = 1003;

-- Check if item exists
SELECT COUNT(*) FROM StationeryItems WHERE ItemId = 1;
```

#### Fix
- Use valid EmployeeNo
- Use valid ItemId
- Ensure employee IsActive = 1
- Ensure item IsActive = 1

---

### **Issue 2: "Timeout expired"**

#### Cause
Database server is slow or unreachable

#### Check
```sql
-- In SQL Server: Run simple query
SELECT 1;

-- If this fails, server is down
```

#### Fix
- Restart SQL Server
- Check network connection
- Check server performance
- Increase timeout if needed

---

### **Issue 3: "Cannot insert NULL into required column"**

#### Cause
Required property not set

#### Check Logs
```
Entity: StationeryRequest
Properties:
  Status: NULL
```

#### Fix
- Set Status = "Pending" for new requests
- Set all [Required] properties
- Don't pass null to required fields

---

### **Issue 4: "Invalid column name"**

#### Cause
Database column doesn't exist

#### Check
```sql
-- View all columns in a table
EXEC sp_columns 'StationeryRequests';
```

#### Fix
- Run migrations
- Update database schema
- Check column name spelling

---

## **STEP 7: MANUAL TEST INSERT**

### Test if database accepts data

```sql
-- 1. Clear any test data first
DELETE FROM StationeryRequests WHERE Purpose = 'DATABASE TEST';

-- 2. Insert test request
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO StationeryRequests 
    (EmployeeNo, Status, TotalAmount, CreatedAt, RejectionReason, ApprovedByEmployeeNo, ApprovedAt, WithdrawnAt, CancellationRequestedAt, CancelledAt, CancelledByEmployeeNo, CancellationReason)
    VALUES 
    (1003, 'Pending', 100.00, GETDATE(), NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);
    
    PRINT '? Insert successful';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '? Insert failed:';
    PRINT ERROR_MESSAGE();
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR);
END CATCH
```

**Expected Result:** "? Insert successful"

---

## **STEP 8: CHECK APPLICATION LOGS**

### Where to Find Logs
```
Visual Studio ? Debug ? Output Window
Select: "Debug" or "ASP.NET Core Web Server"
```

### What to Look For
```
[DbContext] – All database operations
[CreateRequest] – Request creation details
[WithdrawRequest] – Withdrawal details
[CancelRequest] – Cancellation details
```

---

## **STEP 9: ENABLE DETAILED LOGGING**

### appsettings.json (for development)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

### This will show:
- All SQL queries executed
- Parameter values
- Entity state changes
- All errors with details

---

## **STEP 10: DIAGNOSTIC QUERIES**

### Get Request Count
```sql
SELECT 
    COUNT(*) as TotalRequests,
    SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) as PendingRequests,
    SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END) as ApprovedRequests
FROM StationeryRequests;
```

### Get Items with Low Stock
```sql
SELECT ItemId, ItemName, AvailableQuantity, UnitPrice
FROM StationeryItems
WHERE AvailableQuantity < 10 AND IsActive = 1
ORDER BY AvailableQuantity ASC;
```

### Get Active Employees
```sql
SELECT EmployeeNo, Name, Email, Role
FROM Users
WHERE IsActive = 1
ORDER BY EmployeeNo;
```

### Check for Constraint Violations
```sql
-- Find orphaned requests (employee doesn't exist)
SELECT r.RequestId, r.EmployeeNo
FROM StationeryRequests r
LEFT JOIN Users u ON r.EmployeeNo = u.EmployeeNo
WHERE u.EmployeeNo IS NULL;
```

---

## ? **DIAGNOSTIC CHECKLIST**

- [ ] Connection string correct
- [ ] Database exists
- [ ] All tables created
- [ ] All foreign keys present
- [ ] Test employee exists (EmployeeNo = 1003)
- [ ] Test item exists (ItemId = 1)
- [ ] Role threshold exists
- [ ] Can insert test data
- [ ] Logs showing in output window
- [ ] No database timeout errors

---

## ?? **QUICK TROUBLESHOOTING FLOW**

```
Error occurs
    ?
Check logs for [DbContext]
    ?? FK Error #547? ? Check referenced data exists
    ?? Timeout? ? Check SQL Server running
    ?? NULL column? ? Check required fields set
    ?? Invalid column? ? Check database migrated
    ?? Other? ? Check full error message
    ?
Run diagnostic SQL
    ?? Verify tables exist
    ?? Verify foreign keys
    ?? Verify test data
    ?? Test manual insert
    ?
? Problem solved OR
? Escalate with logs
```

---

**Use this guide with the detailed logs to quickly identify and fix database issues!** ??
