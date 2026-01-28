-- ============================================================================
-- DIAGNOSTIC SCRIPT: Inventory Management Issues
-- Purpose: Diagnose and verify quantity restoration logic
-- ============================================================================

-- ============================================================================
-- PART 1: VERIFY DATABASE SCHEMA
-- ============================================================================
PRINT '===== PART 1: DATABASE SCHEMA VERIFICATION ====='
PRINT ''

-- Check StationeryItems table
PRINT 'StationeryItems table structure:'
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'StationeryItems'
ORDER BY ORDINAL_POSITION;

-- Check StationeryRequests table
PRINT ''
PRINT 'StationeryRequests table structure:'
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'StationeryRequests'
ORDER BY ORDINAL_POSITION;

-- Check RequestItems table
PRINT ''
PRINT 'RequestItems table structure:'
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'RequestItems'
ORDER BY ORDINAL_POSITION;

-- ============================================================================
-- PART 2: CURRENT INVENTORY STATUS
-- ============================================================================
PRINT ''
PRINT '===== PART 2: CURRENT INVENTORY STATUS ====='
PRINT ''

PRINT 'All Stationery Items and their quantities:'
SELECT 
    ItemId,
    ItemName,
    Category,
    AvailableQuantity,
    UnitPrice,
    IsActive
FROM StationeryItems
ORDER BY ItemId;

-- ============================================================================
-- PART 3: REQUEST STATUS ANALYSIS
-- ============================================================================
PRINT ''
PRINT '===== PART 3: REQUEST STATUS ANALYSIS ====='
PRINT ''

PRINT 'Requests by Status:'
SELECT 
    Status,
    COUNT(*) as 'Count',
    MIN(CreatedAt) as 'Oldest',
    MAX(CreatedAt) as 'Newest'
FROM StationeryRequests
GROUP BY Status
ORDER BY Status;

-- ============================================================================
-- PART 4: DETAILED REQUEST AND ITEM RELATIONSHIP
-- ============================================================================
PRINT ''
PRINT '===== PART 4: REQUEST AND ITEM RELATIONSHIP ====='
PRINT ''

PRINT 'All requests with their items and quantities:'
SELECT 
    sr.RequestId,
    sr.EmployeeNo,
    sr.Status,
    sr.CreatedAt,
    sr.ApprovedAt,
    ri.ItemId,
    si.ItemName,
    ri.QuantityRequested,
    si.AvailableQuantity,
    sr.TotalAmount
FROM StationeryRequests sr
LEFT JOIN RequestItems ri ON sr.RequestId = ri.RequestId
LEFT JOIN StationeryItems si ON ri.ItemId = si.ItemId
ORDER BY sr.RequestId DESC, ri.ItemId;

-- ============================================================================
-- PART 5: PROBLEM DETECTION - APPROVED REQUESTS
-- ============================================================================
PRINT ''
PRINT '===== PART 5: PROBLEM DETECTION - APPROVED REQUESTS ====='
PRINT ''

PRINT 'Approved requests (quantities SHOULD have been deducted):'
SELECT 
    sr.RequestId,
    sr.EmployeeNo,
    sr.Status,
    sr.ApprovedAt,
    ri.ItemId,
    si.ItemName,
    ri.QuantityRequested,
    si.AvailableQuantity,
    CASE 
        WHEN si.AvailableQuantity >= ri.QuantityRequested THEN 'POSSIBLE PROBLEM: Quantity NOT deducted'
        ELSE 'OK: Quantity was deducted'
    END as 'Status_Check'
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
INNER JOIN StationeryItems si ON ri.ItemId = si.ItemId
WHERE sr.Status = 'Approved'
ORDER BY sr.RequestId DESC;

-- ============================================================================
-- PART 6: PROBLEM DETECTION - CANCELLED REQUESTS
-- ============================================================================
PRINT ''
PRINT '===== PART 6: PROBLEM DETECTION - CANCELLED REQUESTS ====='
PRINT ''

PRINT 'Cancelled requests (quantities SHOULD have been restored):'
SELECT 
    sr.RequestId,
    sr.EmployeeNo,
    sr.Status,
    sr.CancelledAt,
    ri.ItemId,
    si.ItemName,
    ri.QuantityRequested,
    si.AvailableQuantity
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
INNER JOIN StationeryItems si ON ri.ItemId = si.ItemId
WHERE sr.Status = 'Cancelled'
ORDER BY sr.RequestId DESC;

-- ============================================================================
-- PART 7: PROBLEM DETECTION - WITHDRAWN REQUESTS
-- ============================================================================
PRINT ''
PRINT '===== PART 7: PROBLEM DETECTION - WITHDRAWN REQUESTS ====='
PRINT ''

PRINT 'Withdrawn requests (should be PENDING before withdrawal):'
SELECT 
    sr.RequestId,
    sr.EmployeeNo,
    sr.Status,
    sr.WithdrawnAt,
    ri.ItemId,
    si.ItemName,
    ri.QuantityRequested,
    si.AvailableQuantity
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
INNER JOIN StationeryItems si ON ri.ItemId = si.ItemId
WHERE sr.Status = 'Withdrawn'
ORDER BY sr.RequestId DESC;

-- ============================================================================
-- PART 8: PROBLEM DETECTION - REJECTED REQUESTS
-- ============================================================================
PRINT ''
PRINT '===== PART 8: PROBLEM DETECTION - REJECTED REQUESTS ====='
PRINT ''

PRINT 'Rejected requests (should be PENDING before rejection):'
SELECT 
    sr.RequestId,
    sr.EmployeeNo,
    sr.Status,
    sr.ApprovedAt as RejectedAt,
    ri.ItemId,
    si.ItemName,
    ri.QuantityRequested,
    si.AvailableQuantity
FROM StationeryRequests sr
INNER JOIN RequestItems ri ON sr.RequestId = ri.RequestId
INNER JOIN StationeryItems si ON ri.ItemId = si.ItemId
WHERE sr.Status = 'Rejected'
ORDER BY sr.RequestId DESC;

-- ============================================================================
-- PART 9: MANUAL QUANTITY VERIFICATION
-- ============================================================================
PRINT ''
PRINT '===== PART 9: INVENTORY AUDIT ====='
PRINT ''

PRINT 'Inventory Discrepancies Check:'
SELECT 
    si.ItemId,
    si.ItemName,
    si.AvailableQuantity as 'Current_Quantity',
    (SELECT COALESCE(SUM(ri.QuantityRequested), 0)
     FROM RequestItems ri
     INNER JOIN StationeryRequests sr ON ri.RequestId = sr.RequestId
     WHERE ri.ItemId = si.ItemId AND sr.Status IN ('Approved', 'CancelRequested')
    ) as 'Quantity_Locked_In_Approved_Requests',
    (SELECT COALESCE(SUM(ri.QuantityRequested), 0)
     FROM RequestItems ri
     INNER JOIN StationeryRequests sr ON ri.RequestId = sr.RequestId
     WHERE ri.ItemId = si.ItemId AND sr.Status IN ('Cancelled', 'Withdrawn', 'Rejected')
    ) as 'Quantity_In_Final_State_Requests'
FROM StationeryItems si
ORDER BY si.ItemId;

-- ============================================================================
-- PART 10: TEST SCENARIO - Create sample request if needed
-- ============================================================================
PRINT ''
PRINT '===== PART 10: SAMPLE INVENTORY SNAPSHOT ====='
PRINT ''

PRINT 'Items with lowest quantities (potential issues):'
SELECT TOP 10
    ItemId,
    ItemName,
    AvailableQuantity,
    UnitPrice,
    IsActive
FROM StationeryItems
ORDER BY AvailableQuantity ASC;

-- ============================================================================
-- INTERPRETATION GUIDE
-- ============================================================================
/*
WHAT THIS SCRIPT CHECKS:

1. PART 1: Confirms all required columns exist
   - StationeryItems must have: ItemId, ItemName, AvailableQuantity
   - StationeryRequests must have: RequestId, Status, ApprovedAt, WithdrawnAt, CancelledAt
   - RequestItems must have: RequestId, ItemId, QuantityRequested

2. PART 2: Shows current state of all items

3. PART 3: Shows distribution of requests by status

4. PART 5: CRITICAL CHECK
   - If Approved request shows AvailableQuantity >= QuantityRequested
   - This means quantities were NOT deducted
   - The ApproveRequestAsync method may not be working

5. PART 6: Cancelled requests should have restored quantities
   - But they might not if cancellation wasn't approved properly

6. PART 7-8: Withdrawn/Rejected should NOT affect quantities
   - Because they reject PENDING requests (before deduction)

7. PART 9: INVENTORY AUDIT
   - Validates total quantity allocation
   - Shows locked vs final state quantities

EXPECTED BEHAVIOR:
- Pending: No quantity deducted
- Approved: Quantity deducted immediately
- Withdrawn: Status changes, NO quantity change (was Pending)
- Rejected: Status changes, NO quantity change (was Pending)
- CancelRequested: Quantity still locked (was Approved)
- Cancelled: Quantity RESTORED (was Approved)

COMMON ISSUES:
1. Approved requests but quantity not deducted
   ? ApproveRequestAsync not saving quantity changes
2. Cancelled but quantity not restored
   ? ApproveCancellationAsync not restoring properly
3. AvailableQuantity negative or impossible
   ? Data corruption, may need manual correction
*/

-- ============================================================================
-- CLEANUP: Remove this script after diagnosing
-- ============================================================================
PRINT ''
PRINT '===== DIAGNOSTIC COMPLETE ====='
PRINT 'Review the above sections to identify inventory issues'
PRINT ''
