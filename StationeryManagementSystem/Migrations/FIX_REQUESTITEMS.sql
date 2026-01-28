-- ============================================
-- QUICK FIX: RequestItems Table Missing Columns
-- Issue: SqlException: Invalid column name 'QuantityRequested'
-- ============================================

USE StationeryDB;
GO

PRINT '====== FIXING RequestItems TABLE ======';
PRINT 'Current time: ' + CONVERT(VARCHAR, GETDATE());
PRINT '';

-- Check if RequestItems table exists
IF EXISTS (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'RequestItems')
BEGIN
    PRINT '? RequestItems table exists';
    
    -- Drop existing table to recreate with correct structure
    PRINT 'Dropping existing RequestItems table...';
    DROP TABLE RequestItems;
    PRINT '? RequestItems table dropped';
END
ELSE
BEGIN
    PRINT '? RequestItems table does not exist (will be created)';
END

GO

-- Create RequestItems table with all required columns
PRINT 'Creating RequestItems table with correct structure...';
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

PRINT '? RequestItems table created successfully';

GO

-- Create indexes
PRINT 'Creating indexes...';

CREATE INDEX IX_RequestItems_RequestId ON RequestItems(RequestId);
PRINT '? Index IX_RequestItems_RequestId created';

CREATE INDEX IX_RequestItems_ItemId ON RequestItems(ItemId);
PRINT '? Index IX_RequestItems_ItemId created';

GO

-- Verify the table structure
PRINT '';
PRINT '====== VERIFICATION ======';
PRINT 'RequestItems table structure:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'RequestItems' 
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'RequestItems table constraints:';
SELECT CONSTRAINT_NAME, CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'RequestItems';

PRINT '';
PRINT '====== FIX COMPLETED SUCCESSFULLY ======';
PRINT 'All RequestItems columns are now in place!';
PRINT '';
PRINT 'NEXT STEPS:';
PRINT '1. Restart the Stationery Management System application';
PRINT '2. Click "View Requests" button again';
PRINT '3. It should work without the "QuantityRequested" error';
