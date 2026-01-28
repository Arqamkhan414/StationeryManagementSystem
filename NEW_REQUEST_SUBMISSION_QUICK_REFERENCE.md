# NEW REQUEST SUBMISSION - QUICK REFERENCE

## Form Inputs

| Field | Type | Required | Range | Purpose |
|-------|------|----------|-------|---------|
| ItemId | Select | Yes | Valid item | Stationery item to request |
| Quantity | Number | Yes | 1-10000 | How many units |
| FromDate | Date | Yes | - | Request start date |
| ToDate | Date | Yes | >= FromDate | Request end date |

---

## Validation Chain

```
1. ModelState ?
2. FromDate <= ToDate ?
3. Employee Active ?
4. Item Exists & Active ?
5. Stock Available ?
6. THRESHOLD CHECK ? CRITICAL
   ?? If exceeds: BLOCK request
```

---

## Key Validations

### Threshold Checking
```csharp
var roleThreshold = _context.RoleThresholds
    .FirstOrDefaultAsync(rt => rt.Role == employee.Role);

if (totalCost > threshold.MaxAmount)
    // BLOCK REQUEST
```

### What Gets Saved
- StationeryRequest (Status = "Pending")
- RequestItem (with price snapshot)
- Both linked by RequestId

### What Gets Logged
- Successful requests
- Threshold validations
- Errors with details

---

## Error Messages

| Error | Trigger |
|-------|---------|
| "Item is required" | Missing ItemId |
| "Quantity required" | Missing quantity |
| "Date validation" | FromDate > ToDate |
| "Item not available" | Item inactive/deleted |
| "Only X units available" | Insufficient stock |
| "Exceeds spending limit" | Cost > threshold |

---

## Database Operations

### On Success
1. Insert StationeryRequest
2. Insert RequestItem
3. Commit transaction

### On Failure
1. No changes
2. Return form with errors
3. No partial saves

---

## Request Object Structure

```
StationeryRequest
?? RequestId (auto)
?? EmployeeNo (current employee)
?? Status = "Pending"
?? CreatedAt (current UTC time)
?? TotalAmount (calculated)
?? ApprovedByEmployeeNo (NULL initially)
?? RequestItems
   ?? ItemId
   ?? QuantityRequested
   ?? UnitPrice (snapshot)
```

---

## View Features

- **Real-time calculation** of total cost
- **Live stock display** from item selection
- **Summary panel** showing calculated totals
- **Error alerts** with specific reasons
- **Threshold warning** if exceeded
- **Mobile responsive** form layout

---

## Role Integration

Employee role automatically:
1. Fetched from Employee table
2. Matched against RoleThresholds
3. Threshold applied to request
4. Logged with request details

Example:
```
Employee Role: "Manager"
Manager Threshold: ?10,000
Request Total: ?8,500
Result: ? Approved for submission
```

---

## Files Modified (2)

1. EmployeeViewModel.cs - Added validation models
2. EmployeeController.cs - Added threshold logic
3. CreateRequest.cshtml - New enhanced form

---

## Build Status
? **Successful**

## Threshold Blocking
? **Working** - Prevents overspending

## Request Integrity
? **Protected** - All validations enforced
