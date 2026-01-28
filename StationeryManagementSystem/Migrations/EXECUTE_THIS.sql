-- ============================================
-- DATABASE MIGRATION - STATIONERY MANAGEMENT SYSTEM
-- Issue: Invalid column name 'IsActive'
-- Solution: Add missing columns and tables
-- ============================================
-- 
-- INSTRUCTIONS:
-- 1. Open SQL Server Management Studio
-- 2. Connect to: DESKTOP-SKVJ05R
-- 3. Select Database: StationeryDB
-- 4. New Query (Ctrl+N)
-- 5. Copy ALL the SQL below
-- 6. Paste into query window
-- 7. Execute (F5 or Ctrl+E)
-- 8. If no errors, migration is complete
-- 9. Restart the application
--
-- ============================================

USE StationeryDB;
GO

PRINT '====== STATIONERY MANAGEMENT SYSTEM DATABASE MIGRATION ======';
PRINT 'Starting migration at ' + CONVERT(VARCHAR, GETDATE());
PRINT '';

-- ============================================
-- 1. ADD IsActive TO Users TABLE
-- ============================================
PRINT 'Step 1: Adding IsActive to Users table...';

IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsActive'
)
BEGIN
    ALTER TABLE Users
    ADD IsActive BIT NOT NULL DEFAULT 1;
    
    PRINT '? IsActive column added to Users table';
END
ELSE
BEGIN
    PRINT '? IsActive column already exists in Users table';
END

GO

-- ============================================
-- 2. ADD Category TO StationeryItems TABLE
-- ============================================
PRINT 'Step 2: Adding Category to StationeryItems table...';

IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryItems' AND COLUMN_NAME = 'Category'
)
BEGIN
    ALTER TABLE StationeryItems
    ADD Category NVARCHAR(50) NULL;
    
    PRINT '? Category column added to StationeryItems table';
END
ELSE
BEGIN
    PRINT '? Category column already exists in StationeryItems table';
END

GO

-- ============================================
-- 3. ADD IsActive TO StationeryItems TABLE
-- ============================================
PRINT 'Step 3: Adding IsActive to StationeryItems table...';

IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryItems' AND COLUMN_NAME = 'IsActive'
)
BEGIN
    ALTER TABLE StationeryItems
    ADD IsActive BIT NOT NULL DEFAULT 1;
    
    PRINT '? IsActive column added to StationeryItems table';
END
ELSE
BEGIN
    PRINT '? IsActive column already exists in StationeryItems table';
END

GO

-- ============================================
-- 4. ADD ApprovedByEmployeeNo TO StationeryRequests
-- ============================================
PRINT 'Step 4: Adding ApprovedByEmployeeNo to StationeryRequests table...';

IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'ApprovedByEmployeeNo'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD ApprovedByEmployeeNo INT NULL;
    
    PRINT '? ApprovedByEmployeeNo column added to StationeryRequests table';
END
ELSE
BEGIN
    PRINT '? ApprovedByEmployeeNo column already exists in StationeryRequests table';
END

GO

-- ============================================
-- 5. ADD ApprovedAt TO StationeryRequests
-- ============================================
PRINT 'Step 5: Adding ApprovedAt to StationeryRequests table...';

IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'ApprovedAt'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD ApprovedAt DATETIME NULL;
    
    PRINT '? ApprovedAt column added to StationeryRequests table';
END
ELSE
BEGIN
    PRINT '? ApprovedAt column already exists in StationeryRequests table';
END

GO

-- ============================================
-- 6. ADD RejectionReason TO StationeryRequests
-- ============================================
PRINT 'Step 6: Adding RejectionReason to StationeryRequests table...';

IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'RejectionReason'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD RejectionReason NVARCHAR(500) NULL;
    
    PRINT '? RejectionReason column added to StationeryRequests table';
END
ELSE
BEGIN
    PRINT '? RejectionReason column already exists in StationeryRequests table';
END

GO

-- ============================================
-- 7. CREATE RequestItems TABLE
-- ============================================
PRINT 'Step 7: Creating RequestItems table...';

IF NOT EXISTS (
    SELECT TABLE_NAME 
    FROM INFORMATION_SCHEMA.TABLES 
    WHERE TABLE_NAME = 'RequestItems'
)
BEGIN
    CREATE TABLE RequestItems (
        RequestItemId INT PRIMARY KEY IDENTITY(1,1),
        RequestId INT NOT NULL,
        ItemId INT NOT NULL,
        QuantityRequested INT NOT NULL,
        UnitPrice DECIMAL(10, 2) NULL,
        CONSTRAINT FK_RequestItems_Requests FOREIGN KEY (RequestId) 
            REFERENCES StationeryRequests(RequestId) ON DELETE CASCADE,
        CONSTRAINT FK_RequestItems_Items FOREIGN KEY (ItemId) 
            REFERENCES StationeryItems(ItemId) ON DELETE NO ACTION
    );
    
    PRINT '? RequestItems table created';
END
ELSE
BEGIN
    PRINT '? RequestItems table already exists';
END

GO

-- ============================================
-- 8. CREATE INDEXES ON RequestItems
-- ============================================
PRINT 'Step 8: Creating indexes on RequestItems...';

IF NOT EXISTS (
    SELECT INDEX_NAME 
    FROM sys.indexes 
    WHERE OBJECT_ID = OBJECT_ID('RequestItems') AND NAME = 'IX_RequestItems_RequestId'
)
BEGIN
    CREATE INDEX IX_RequestItems_RequestId ON RequestItems(RequestId);
    PRINT '? Index IX_RequestItems_RequestId created';
END
ELSE
BEGIN
    PRINT '? Index IX_RequestItems_RequestId already exists';
END

IF NOT EXISTS (
    SELECT INDEX_NAME 
    FROM sys.indexes 
    WHERE OBJECT_ID = OBJECT_ID('RequestItems') AND NAME = 'IX_RequestItems_ItemId'
)
BEGIN
    CREATE INDEX IX_RequestItems_ItemId ON RequestItems(ItemId);
    PRINT '? Index IX_RequestItems_ItemId created';
END
ELSE
BEGIN
    PRINT '? Index IX_RequestItems_ItemId already exists';
END

GO

-- ============================================
-- 9. ADD FOREIGN KEY FOR ApprovedByEmployeeNo
-- ============================================
PRINT 'Step 9: Adding foreign key constraint...';

IF NOT EXISTS (
    SELECT CONSTRAINT_NAME 
    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
    WHERE TABLE_NAME = 'StationeryRequests' 
    AND CONSTRAINT_NAME = 'FK_StationeryRequests_ApprovedBy'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD CONSTRAINT FK_StationeryRequests_ApprovedBy
    FOREIGN KEY (ApprovedByEmployeeNo) REFERENCES Users(EmployeeNo);
    
    PRINT '? Foreign key FK_StationeryRequests_ApprovedBy added';
END
ELSE
BEGIN
    PRINT '? Foreign key FK_StationeryRequests_ApprovedBy already exists';
END

GO

-- ============================================
-- VERIFICATION QUERIES
-- ============================================
PRINT '';
PRINT '====== VERIFICATION ======';
PRINT 'Verifying Users table structure:';
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Users' 
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'Verifying StationeryItems table structure:';
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryItems' 
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'Verifying StationeryRequests table structure:';
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'StationeryRequests' 
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'Verifying RequestItems table:';
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'RequestItems';

PRINT '';
PRINT '====== MIGRATION COMPLETED SUCCESSFULLY ======';
PRINT 'Completed at ' + CONVERT(VARCHAR, GETDATE());
PRINT '';
PRINT 'NEXT STEPS:';
PRINT '1. Restart the Stationery Management System application';
PRINT '2. Navigate to Admin Dashboard';
PRINT '3. Verify no "Invalid column" errors appear';
PRINT '';
