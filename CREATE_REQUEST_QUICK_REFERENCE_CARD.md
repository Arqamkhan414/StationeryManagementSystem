# CREATE REQUEST - QUICK REFERENCE CARD

## ? **KEY FEATURES AT A GLANCE**

### **5-Level Validation**
```
1?? Employee  (exists & active)
2?? Item      (exists & available)
3?? Quantity  (positive & in stock)
4?? Dates     (valid range ? 30 days)
5?? Spending  (within role threshold)
```

### **Logging Levels**
```
?? Information: Key events (5 logs)
?? Debug: Detailed steps (5 logs)
?? Warning: Validation failures (8 logs)
? Error: Critical issues (2 types)
```

### **Error Handling**
```
? Try-catch blocks for all operations
? Database transaction rollback on error
? Specific error messages to user
? Full exception logging to file
```

---

## ?? **VALIDATION QUICK CHECK**

| Validation | Checks | Logs |
|-----------|--------|------|
| **Employee** | exists, active | Name, role |
| **Item** | exists, active | Name, qty |
| **Quantity** | >0, in stock | Requested vs available |
| **Dates** | valid, ?30 days | Range in days |
| **Spending** | ? threshold | Amount vs threshold |

---

## ?? **LOG LOCATION**

```
Visual Studio
  ? Output Window
  ? Show output from: "ASP.NET Core Web Server"
  ? Search: "[CreateRequest]"
```

---

## ?? **COMMON SCENARIOS**

| Scenario | Status | Log |
|----------|--------|-----|
| All valid | ? Created | REQUEST CREATED SUCCESSFULLY |
| No stock | ? Error | Insufficient stock |
| Bad dates | ? Error | Invalid date range |
| Exceeds limit | ? Error | Spending limit exceeded |
| DB error | ? Error | DATABASE ERROR |

---

## ? **VERIFICATION**

```
Build:     ? SUCCESSFUL
Errors:    0
Warnings:  0
Ready:     ? YES
```

---

**See detailed guides for complete information!** ??
