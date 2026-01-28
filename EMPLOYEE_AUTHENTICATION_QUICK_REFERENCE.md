# EMPLOYEE AUTHENTICATION - QUICK REFERENCE

## Files Created (2)

### Authorization Filter
- `Filters/EmployeeAuthorizeAttribute.cs` - Custom employee authorization

### Views
- `Views/Employee/ChangePassword.cshtml` - Password change form

---

## Files Modified (4)

### Controllers
- `Controllers/EmployeeController.cs` - Added authorization filter, change password actions

### ViewModels
- `Models/ViewModels/EmployeeViewModel.cs` - Added ChangePasswordViewModel

### Views
- `Views/Employee/ManageProfile.cshtml` - Added change password link
- `Views/Employee/Shared/_Layout.cshtml` - Added change password to user menu

---

## Key Features

? **Authorization Filter**
```csharp
[EmployeeAuthorize]
public class EmployeeController : Controller { }
```

? **Change Password**
- Old password verification
- New password hashing
- Form validation
- Error handling

? **Security**
- BCrypt password hashing
- CSRF tokens
- Session validation
- Secure password verification

---

## Routes

| Route | Purpose |
|-------|---------|
| `/Employee/ChangePassword` | Change password form |
| `/Account/Login` | Login (both roles) |
| `/Account/Logout` | Logout (both roles) |

---

## Login Behavior

```
Non-Admin User Logs In
  ?
Sets Session (EmployeeNo, Role, Name)
  ?
Redirects to /Employee/Dashboard
  ?
EmployeeAuthorize filter validates
  ?
Access granted (if role != Admin)
```

---

## Password Change Flow

```
1. GET /Employee/ChangePassword ? Show form
2. User enters:
   - Old password
   - New password
   - Confirm password
3. POST validation
4. BCrypt verify old password
5. Hash new password
6. Update database
7. Redirect to profile
```

---

## Build Status
? **Successful**

## Production Ready
? **Yes**

---

## Authorization

- **Admin**: ? `/Admin/*` routes
- **Employee**: ? `/Employee/*` routes
- **Unauthenticated**: ? `/Account/Login`

All protected by `[EmployeeAuthorize]` filter.
