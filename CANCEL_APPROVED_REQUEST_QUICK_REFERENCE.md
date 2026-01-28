# CANCEL APPROVED REQUEST WORKFLOW - QUICK REFERENCE

## What's Implemented

? Request cancellation for Approved requests  
? CancelRequested status (pending manager approval)  
? Stock restoration on approval  
? Manager approval/rejection workflow  
? Audit trail with timestamps  
? Reason tracking  

---

## Status Transitions

```
Approved
  ?
Employee requests cancellation
  ?
CancelRequested ?
  ??? Manager approves ? Cancelled (Stock restored)
  ??? Manager rejects ? Reverts to Approved
```

---

## Status Colors & Icons

| Status | Icon | Color | Meaning |
|--------|------|-------|---------|
| Approved | ? | Success | Request fulfilled |
| CancelRequested | ? | Info (blue) | Pending manager approval |
| Cancelled | ? | Secondary (gray) | Request cancelled, stock restored |

---

## Employee View

**Approved Request Detail**:
- Shows "Request Cancellation" button
- Button leads to cancellation form

**Cancellation Form**:
- Request details (ID, amount, dates)
- Cancellation reason textarea (10-500 chars)
- "What Happens Next" workflow explanation
- Request/Cancel buttons

**CancelRequested Detail**:
- Shows status "CANCEL PENDING"
- Shows requested timestamp
- Shows provided reason
- No actions available (read-only)

---

## Cancellation Reason

| Requirement | Constraint |
|---|---|
| Required | Yes |
| Minimum | 10 characters |
| Maximum | 500 characters |
| Visible to | Employee, Manager |
| Stored for | Audit trail |

---

## Stock Restoration

When manager approves cancellation:

```
Item: Pens
Original: 50 units
After Approval: 40 units (50 - 10 deducted)
After Cancellation: 50 units (restored)
```

**Atomic Transaction**:
- All items restored or none
- No partial restorations

---

## Request Cancellation Workflow

```
1. Employee clicks "Request Cancellation"
   ?
2. Form loads with request details
   ?
3. Employee enters cancellation reason
   ?
4. Employee submits form
   ?
5. Status ? CancelRequested
   ?
6. Manager notified (via notification system)
   ?
7. Manager approves/rejects
   ?? Approve ? Cancelled (Stock restored)
   ?? Reject ? Reverts to Approved
```

---

## Files Modified (8)

1. StationeryRequest.cs - Added cancellation columns
2. RequestService.cs - Added cancellation methods
3. EmployeeController.cs - Added RequestCancellation actions
4. EmployeeViewModel.cs - Added CancellationRequestViewModel
5. RequestViewModel.cs - Updated RequestDetailViewModel
6. RequestCancellation.cshtml - New cancellation form
7. RequestDetail.cshtml - Added cancellation button & status
8. Requests.cshtml - Added cancellation summary & legend

---

## Validation Rules

**Employee Request**:
- Status must be "Approved"
- Employee must be owner
- Reason required (10-500 chars)

**Manager Approval**:
- Status must be "CancelRequested"
- Stock restoration (atomic)
- Timestamp saved

**Manager Rejection**:
- Status must be "CancelRequested"
- Reverts to "Approved"
- Reason cleared

---

## Build Status
? **Successful**

## Security
? **Ownership validated**  
? **Status validated**  
? **CSRF protected**  
? **Transaction safe**  

## Production Ready
? **Yes**
