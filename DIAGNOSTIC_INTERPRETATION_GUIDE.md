# ?? DIAGNOSTIC INTERPRETATION GUIDE

## Running the Diagnostic

### How to Execute
```sql
1. Open SQL Server Management Studio (SSMS)
2. Open: StationeryManagementSystem\Migrations\DIAGNOSTIC_INVENTORY_MANAGEMENT.sql
3. Click "Execute" or press F5
4. Review all output sections
```

### Expected Output Structure
```
===== PART 1: DATABASE SCHEMA VERIFICATION =====
[Lists all columns - should show 9+ columns]

===== PART 2: CURRENT INVENTORY STATUS =====
[Shows all items and their quantities]

===== PART 3: REQUEST STATUS ANALYSIS =====
[Shows count of requests by status]

===== PART 4: REQUEST AND ITEM RELATIONSHIP =====
[Shows which items are in which requests]

===== PART 5: PROBLEM DETECTION - APPROVED REQUESTS =====
[CRITICAL SECTION - Check this]

===== PART 6: PROBLEM DETECTION - CANCELLED REQUESTS =====
[Quantity restoration check]

===== PART 7: PROBLEM DETECTION - WITHDRAWN REQUESTS =====
[Should have no quantity change]

===== PART 8: PROBLEM DETECTION - REJECTED REQUESTS =====
[Should have no quantity change]

===== PART 9: INVENTORY AUDIT =====
[Balance check]
```

---

## ?? GREEN STATUS (Everything Good)

### Expected Output
```
===== PART 5: APPROVED REQUESTS =====
RequestId  | Status      | AvailableQuantity | Status_Check
-----------|-------------|-------------------|------------------
123        | Approved    | 80                | OK: Quantity deducted
124        | Approved    | 45                | OK: Quantity deducted
```

**Interpretation**:
- ? All Approved requests show reduced quantities
- ? Quantities were properly deducted
- ? No issues detected

**Action**: Proceed with deployment


### Expected Output for Cancelled
```
===== PART 6: CANCELLED REQUESTS =====
RequestId  | AvailableQuantity | Notes
-----------|-------------------|----------------
125        | 100               | Quantity restored
```

**Interpretation**:
- ? Cancelled requests show restored quantities
- ? Inventory properly returned
- ? No issues

**Action**: Proceed with deployment


---

## ?? YELLOW STATUS (Minor Data Issues)

### Problem Scenario 1: Approved but Quantity Not Deducted

```
===== PART 5: APPROVED REQUESTS =====
RequestId  | Status      | AvailableQuantity | Status_Check
-----------|-------------|-------------------|------------------
123        | Approved    | 100               | POSSIBLE PROBLEM: Qty NOT deducted
124        | Approved    | 90                | OK: Quantity deducted
```

**Interpretation**:
- ? Request 123 was approved but quantity wasn't deducted
- ?? Historical data issue (from before fix was applied)
- ? New requests will work correctly

**Action**:
```sql
-- Check when this request was created
SELECT RequestId, ApprovedAt, ApprovedByEmployeeNo
FROM StationeryRequests
WHERE RequestId = 123;

-- If created before deployment, it's a legacy issue
-- New requests will work correctly after deployment
```

**Solution**:
```sql
-- OPTIONAL: Fix legacy data (only if needed)
-- Manually deduct quantities for problematic requests

UPDATE StationeryItems
SET AvailableQuantity = AvailableQuantity - 20
WHERE ItemId IN (
    SELECT ri.ItemId
    FROM RequestItems ri
    WHERE ri.RequestId = 123
);
```


### Problem Scenario 2: Cancelled but Quantity Not Restored

```
===== PART 6: CANCELLED REQUESTS =====
RequestId  | Status    | AvailableQuantity | Notes
-----------|-----------|-------------------|----------
125        | Cancelled | 80                | ?? Not restored
```

**Interpretation**:
- ?? Request was cancelled but quantities weren't restored
- ?? Check if cancellation was properly approved
- ?? Possible historical data issue

**Action**:
```sql
-- Check cancellation details
SELECT RequestId, Status, CancelledAt, CancelledByEmployeeNo, ApprovedByEmployeeNo
FROM StationeryRequests
WHERE RequestId = 125;

-- Interpretation:
-- If ApprovedByEmployeeNo = NULL: Never was approved ? No restoration expected
-- If ApprovedByEmployeeNo = NOT NULL AND CancelledByEmployeeNo = NULL: Not properly cancelled
-- If ApprovedByEmployeeNo = NOT NULL AND CancelledByEmployeeNo = NOT NULL: Should be restored
```

**Solution**:
```sql
-- If cancellation was approved, manually restore quantities
UPDATE StationeryItems
SET AvailableQuantity = AvailableQuantity + 20
WHERE ItemId IN (
    SELECT ri.ItemId
    FROM RequestItems ri
    WHERE ri.RequestId = 125
);
```

---

## ?? RED STATUS (Critical Issues)

### Problem 1: Negative Quantity

```
===== PART 2: CURRENT INVENTORY STATUS =====
ItemId | ItemName | AvailableQuantity
-------|----------|-------------------
5      | Pens     | -50               ? NEGATIVE!
```

**Interpretation**:
- ?? CRITICAL: Inventory is negative
- ?? Data corruption detected
- ?? Requires manual correction

**Action** - IMMEDIATE:
```sql
-- Check for conflicting operations
SELECT sr.RequestId, sr.Status, ri.QuantityRequested, si.ItemName
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
INNER JOIN StationeryItems si ON ri.ItemId = si.ItemId
WHERE si.ItemId = 5
ORDER BY sr.RequestId;

-- Calculate total that should be locked
SELECT 
    SUM(CASE WHEN sr.Status = 'Approved' THEN ri.QuantityRequested ELSE 0 END) as 'Locked_Approved',
    SUM(CASE WHEN sr.Status = 'CancelRequested' THEN ri.QuantityRequested ELSE 0 END) as 'Locked_CancelRequested'
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
WHERE ri.ItemId = 5;
```

**Solution**:
1. Contact database administrator
2. Determine the correct inventory level
3. Set correct quantity:
```sql
UPDATE StationeryItems
SET AvailableQuantity = 0  -- Or correct amount
WHERE ItemId = 5;
```
4. Investigate root cause of double-deduction


### Problem 2: Inventory Mismatch

```
===== PART 9: INVENTORY AUDIT =====
ItemId | Current_Quantity | Quantity_Locked_Approved | Total_Should_Be
-------|------------------|--------------------------|------------------
3      | 30               | 50                       | ? MISMATCH!
```

**Interpretation**:
- ?? CRITICAL: Locked quantity exceeds available
- ?? Data integrity issue
- ?? Need investigation

**Action**:
```sql
-- Find conflicting approved requests
SELECT sr.RequestId, sr.Status, ri.QuantityRequested
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
WHERE ri.ItemId = 3 AND sr.Status = 'Approved'
ORDER BY sr.ApprovedAt DESC;

-- One of these might be:
-- 1. Duplicate approvals
-- 2. Multiple items in same request not all deducted
-- 3. Approval/Cancellation race condition
```

**Solution**:
1. Identify problem requests
2. Verify which requests are valid
3. Mark invalid ones as Cancelled
4. Restore quantities
5. Implement prevention in code


---

## ? WHAT TO LOOK FOR

### GREEN Indicators ?
```
? Each Approved request shows quantity deducted
? Each Cancelled request shows quantity restored  
? Withdrawn/Rejected show NO quantity change
? All quantities are positive
? Locked + Available = Starting inventory
? No POSSIBLE PROBLEM messages
```

### YELLOW Indicators ??
```
?? Some old requests missing deductions/restorations
?? But newly created ones work correctly
?? Historical data from before fix
```

### RED Indicators ??
```
? Negative quantities
? Locked > Available
? Missing deductions on new requests
? Missing restorations on new cancellations
```

---

## ?? Sample Diagnostic Output Analysis

### GOOD Example
```
===== PART 5: PROBLEM DETECTION - APPROVED REQUESTS =====
RequestId  | Status   | ItemId | ItemName | Qty | Available | Status_Check
-----------|----------|--------|----------|-----|-----------|----------------------------
100        | Approved | 1      | Pens     | 10  | 40        | OK: Quantity was deducted
101        | Approved | 2      | Paper    | 5   | 45        | OK: Quantity was deducted

===== PART 6: PROBLEM DETECTION - CANCELLED REQUESTS =====
RequestId  | ItemId | ItemName | Qty | Available
-----------|--------|----------|-----|----------
102        | 1      | Pens     | 10  | 50
103        | 2      | Paper    | 5   | 50

INTERPRETATION:
? Approved requests show quantities deducted
? Cancelled requests show quantities restored
? Everything looks good
```

### PROBLEMATIC Example
```
===== PART 5: PROBLEM DETECTION - APPROVED REQUESTS =====
RequestId  | Status   | ItemId | ItemName | Qty | Available | Status_Check
-----------|----------|--------|----------|-----|-----------|-----------------------------------
100        | Approved | 1      | Pens     | 10  | 50        | POSSIBLE PROBLEM: Qty NOT deducted
101        | Approved | 2      | Paper    | 5   | 45        | OK: Quantity was deducted

INTERPRETATION:
? Request 100 was approved but quantity wasn't deducted
?? Need to investigate this request
?? Check if this is historical data or current bug
```

---

## ?? Running Fixes (If Needed)

### Fix Missing Deductions
```sql
-- For Approved requests that should have deducted quantity
UPDATE StationeryItems
SET AvailableQuantity = AvailableQuantity - [QuantityRequested]
WHERE ItemId IN (
    SELECT ri.ItemId
    FROM RequestItems ri
    WHERE ri.RequestId = [RequestId]
);
```

### Fix Missing Restorations
```sql
-- For Cancelled requests that should have restored quantity
UPDATE StationeryItems
SET AvailableQuantity = AvailableQuantity + [QuantityRequested]
WHERE ItemId IN (
    SELECT ri.ItemId
    FROM RequestItems ri
    WHERE ri.RequestId = [RequestId]
);
```

### Fix Negative Inventory
```sql
-- Set to safe minimum (0) or correct amount
UPDATE StationeryItems
SET AvailableQuantity = 0
WHERE AvailableQuantity < 0;
```

---

## ?? Next Steps Based on Diagnostic

### ? If GREEN
```
1. Review output - all looks good
2. Proceed with deployment
3. Run smoke tests
4. Enable production monitoring
5. Done!
```

### ?? If YELLOW
```
1. Review problematic requests
2. Determine if historical (pre-fix) or current
3. Optionally fix legacy data (nice to have)
4. Deploy fix - new requests will work correctly
5. Monitor for issues
```

### ?? If RED
```
1. STOP - Do not deploy
2. Contact database administrator
3. Investigate root cause
4. Apply data corrections
5. Re-run diagnostic
6. Once GREEN, proceed with deployment
```

---

**Key Point**: After the fix is deployed, all NEW requests will work correctly. Old data issues may exist but won't affect new operations.

Generated: [Current Date]
Version: 1.0
