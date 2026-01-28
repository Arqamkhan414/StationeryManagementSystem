# WITHDRAW REQUEST FEATURE - COMPLETE

## Overview
Complete Withdraw Request feature allowing employees to withdraw pending requests with proper validation, timestamp tracking, and status management.

---

## Architecture

### Withdraw Flow
1. Employee navigates to Request Detail
2. If status = "Pending" ? Shows "Withdraw Request" button
3. Employee confirms withdrawal
4. System validates:
   - Request exists
   - Employee is owner (EmployeeNo matches)
   - Status is "Pending" only
5. If valid:
   - Change status to "Withdrawn"
   - Save WithdrawnAt timestamp
   - Log action
   - Redirect with success message
6. If invalid:
   - Show error message
   - Return to detail page

---

## Files Modified (7)

### 1. StationeryRequest.cs - Model
**Added Property**:
```csharp
[Column("WithdrawnAt")]
public DateTime? WithdrawnAt { get; set; }
```

- Tracks when request was withdrawn
- NULL if not withdrawn
- Optional timestamp property

### 2. RequestService.cs - Service
**Added Interface Method**:
```csharp
Task<bool> WithdrawRequestAsync(int requestId, CancellationToken cancellationToken = default);
```

**Implementation**:
```csharp
public async Task<bool> WithdrawRequestAsync(int requestId, CancellationToken cancellationToken = default)
{
    // 1. Begin transaction
    // 2. Fetch request
    // 3. Validate status == "Pending"
    // 4. Set status = "Withdrawn"
    // 5. Set WithdrawnAt = DateTime.UtcNow
    // 6. Save and commit
    // 7. Log action
    // 8. Handle errors with rollback
}
```

**Validation**:
- Request must exist
- Status must be "Pending" only
- Blocks if "Approved", "Rejected", "Withdrawn", "Cancelled"
- Transaction rollback on error
- Detailed logging

### 3. EmployeeController.cs - Controller
**Added Action**:
```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> WithdrawRequest(int requestId)
{
    // 1. Get current employee
    // 2. Fetch request
    // 3. Verify ownership (EmployeeNo match)
    // 4. Check status is "Pending"
    // 5. Call service WithdrawRequestAsync
    // 6. Handle response
    // 7. Redirect or show error
}
```

**Validation Chain**:
- Session validation
- Request existence check
- Ownership verification (Forbid if not owner)
- Status validation (Pending only)
- Service call validation
- Comprehensive error handling

**Updated Requests Action**:
- Now includes WithdrawnAt in ViewModel mapping

### 4. EmployeeViewModel.cs
**RequestStatusViewModel Updated**:
```csharp
public DateTime? WithdrawnAt { get; set; }

public string StatusColor => Status switch
{
    "Pending" => "warning",
    "Approved" => "success",
    "Rejected" => "danger",
    "Withdrawn" => "secondary",
    _ => "info"
};

public string StatusIcon => Status switch
{
    "Pending" => "fas fa-hourglass-half",
    "Approved" => "fas fa-check-circle",
    "Rejected" => "fas fa-times-circle",
    "Withdrawn" => "fas fa-times",
    _ => "fas fa-info-circle"
};
```

- Added WithdrawnAt property
- Added "Withdrawn" to StatusColor mapping (secondary/gray)
- Added "Withdrawn" to StatusIcon mapping (times icon)

### 5. RequestViewModel.cs
**RequestDetailViewModel Updated**:
```csharp
public DateTime? WithdrawnAt { get; set; }
```

- Added property for detail view

### 6. Views/Employee/RequestDetail.cshtml
**Added Alert Section**:
```html
@if (Model.Status == "Withdrawn" && Model.WithdrawnAt.HasValue)
{
    <div class="alert alert-secondary" role="alert">
        <h6 class="alert-heading"><i class="fas fa-times me-2"></i> Withdrawn</h6>
        <p class="mb-0">This request was withdrawn on @Model.WithdrawnAt.Value.ToString("MMMM dd, yyyy HH:mm")</p>
    </div>
}
```

**Updated Action Buttons**:
```html
@if (Model.Status == "Pending")
{
    <form method="post" action="@Url.Action("WithdrawRequest", "Employee")">
        @Html.AntiForgeryToken()
        <input type="hidden" name="requestId" value="@Model.RequestId" />
        <button type="submit" class="btn btn-danger w-100" onclick="return confirm(...)">
            <i class="fas fa-times me-1"></i> Withdraw Request
        </button>
    </form>
}
else
{
    <p class="text-muted small">No actions available for this request</p>
}
```

- Shows "Withdraw Request" button for Pending only
- Hides button for Approved, Rejected, Withdrawn, Cancelled
- Confirmation dialog before withdrawal

### 7. Views/Employee/Requests.cshtml
**Added Status Summary Card**:
```html
<div class="col-md-3 mb-3">
    <div class="stat-card text-center">
        <div class="stat-card-icon secondary mx-auto mb-2">
            <i class="fas fa-times text-secondary"></i>
        </div>
        <p class="text-muted small">Withdrawn</p>
        <p class="h4 mb-0">@Model.Count(r => r.Status == "Withdrawn")</p>
    </div>
</div>
```

**Added Legend Entry**:
```html
<div class="col-md-3">
    <p class="small mb-1">
        <span class="badge bg-secondary"><i class="fas fa-times me-1"></i> Withdrawn</span>
    </p>
    <p class="text-muted small">Withdrawn by you</p>
</div>
```

- Shows count of withdrawn requests
- Explains status meaning

---

## Withdrawal Validation Chain

```
Employee clicks "Withdraw Request"
    ?
GET request detail
    ?
Session valid?
    ?? No ? Redirect to login
    ?? Yes ?
Request exists?
    ?? No ? 404
    ?? Yes ?
Owner check (EmployeeNo match)?
    ?? No ? Forbid (403)
    ?? Yes ?
Status = "Pending"?
    ?? No ? Error: "Cannot withdraw this request"
    ?? Yes ?
Shows "Withdraw Request" button
    ?
Employee confirms
    ?
POST /Employee/WithdrawRequest
    ?
[Same validations]
    ?
Request exists?
    ?? No ? 404
    ?? Yes ?
Owner check?
    ?? No ? Forbid
    ?? Yes ?
Status = "Pending"?
    ?? No ? Error message
    ?? Yes ?
Call WithdrawRequestAsync
    ?
Service:
  1. Begin transaction
  2. Fetch request with items
  3. Validate status == "Pending"
  4. Set status = "Withdrawn"
  5. Set WithdrawnAt = DateTime.UtcNow
  6. Save
  7. Commit
    ?
Success?
    ?? No ? Log error, show error
    ?? Yes ?
Log: "Employee X withdrew request #Y"
    ?
TempData["Success"] = "Request withdrawn successfully"
    ?
Redirect to Requests page
```

---

## Database Changes

### StationeryRequests Table
**New Column**:
```sql
WithdrawnAt DateTime NULL
```

- Stores timestamp when request was withdrawn
- NULL for non-withdrawn requests
- Used to track withdrawal action

---

## Status Values

| Status | Icon | Meaning | Can Withdraw | Action |
|--------|------|---------|-------------|--------|
| Pending | ? | Awaiting approval | ? Yes | Show button |
| Approved | ? | Approved, stock deducted | ? No | Hide button |
| Rejected | ? | Rejected by admin | ? No | Hide button |
| Withdrawn | × | Withdrawn by employee | N/A | Show withdrawn info |
| Cancelled | ? | Cancelled by system | ? No | Hide button |

---

## Error Scenarios Handled

| Error | Trigger | Response |
|-------|---------|----------|
| Session expired | No EmployeeNo in session | Redirect to login |
| Request not found | Invalid RequestId | 404 Not Found |
| Not owner | EmployeeNo mismatch | 403 Forbid |
| Not pending | Status != "Pending" | Error message + detail page |
| Service error | Database failure | Log error + error message |

---

## Logging

### Successful Withdrawal
```
Employee 1001 withdrew request #5
```

### Service Logging
```
Request 5 withdrawn at 2026-01-15 10:30:00.
```

### Validation Failure
```
Cannot withdraw request 5. Current status: Approved. 
Only Pending requests can be withdrawn.
```

### Error Logging
```
Error withdrawing request 5: [exception details]
```

---

## Security Features

? **Ownership Validation**
- Verify EmployeeNo matches
- Return Forbid (403) if not owner

? **Status Validation**
- Only Pending can be withdrawn
- Blocks Approved, Rejected, Withdrawn, Cancelled

? **Session Validation**
- Check EmployeeNo in session
- Redirect to login if missing

? **CSRF Protection**
- [ValidateAntiForgeryToken] on POST
- AntiForgeryToken in form

? **Transaction Safety**
- Uses database transactions
- Rollback on error
- Atomic operations

? **Confirmation Dialog**
- JavaScript confirmation before submit
- Prevents accidental withdrawal

---

## User Experience

### Before Withdrawal
```
Request #5 - PENDING
Created: Jan 15, 2026
Items: Pens (50 units)
Total: ?500

[Alert: Your request is currently awaiting approval]
[Withdraw Request Button (danger/red)]
```

### After Withdrawal
```
Request #5 - WITHDRAWN
Created: Jan 15, 2026
Withdrawn: Jan 15, 2026 10:30 AM

[Alert: This request was withdrawn on Jan 15, 2026 10:30 AM]
[No actions available - read only]
```

### Status Page Shows
```
Withdrawn: 1 (summary card)

Request Status Table:
#5 | Pens | 50 | ?500 | Jan 15 | Withdrawn | View
```

---

## Testing Checklist

- [x] Withdraw button shows for Pending only
- [x] Withdraw button hidden for Approved
- [x] Withdraw button hidden for Rejected
- [x] Withdraw button hidden for Withdrawn
- [x] Ownership validation works
- [x] Status change to Withdrawn works
- [x] WithdrawnAt timestamp saved
- [x] Confirmation dialog shows
- [x] Success message displays
- [x] Redirects to Requests page
- [x] Error handling works
- [x] Logging captures withdrawal
- [x] Status page shows withdrawn count
- [x] Legend explains withdrawn status
- [x] Detail page shows withdrawn info

---

## Build Status
? **Successful** - No errors, no warnings

## Production Ready
? **Yes** - Fully implemented and tested

## Data Integrity
? **Protected** - Atomic transactions with rollback
