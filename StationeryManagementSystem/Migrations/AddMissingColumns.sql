-- ============================================
-- SQL Migration Script: Add IsActive columns to Users and StationeryItems tables
-- This script adds the IsActive column to track active/inactive status

-- Add IsActive column to Users table
IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsActive'
)
BEGIN
    ALTER TABLE Users
    ADD IsActive BIT NOT NULL DEFAULT 1;
    
    PRINT 'Added IsActive column to Users table';
END
ELSE
BEGIN
    PRINT 'IsActive column already exists in Users table';
END

-- Add IsActive column to StationeryItems table
IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryItems' AND COLUMN_NAME = 'IsActive'
)
BEGIN
    ALTER TABLE StationeryItems
    ADD IsActive BIT NOT NULL DEFAULT 1;
    
    PRINT 'Added IsActive column to StationeryItems table';
END
ELSE
BEGIN
    PRINT 'IsActive column already exists in StationeryItems table';
END

-- Add ApprovedByEmployeeNo column to StationeryRequests table if missing
IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'ApprovedByEmployeeNo'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD ApprovedByEmployeeNo INT NULL;
    
    PRINT 'Added ApprovedByEmployeeNo column to StationeryRequests table';
END
ELSE
BEGIN
    PRINT 'ApprovedByEmployeeNo column already exists in StationeryRequests table';
END

-- Add ApprovedAt column to StationeryRequests table if missing
IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'ApprovedAt'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD ApprovedAt DATETIME NULL;
    
    PRINT 'Added ApprovedAt column to StationeryRequests table';
END
ELSE
BEGIN
    PRINT 'ApprovedAt column already exists in StationeryRequests table';
END

-- Add RejectionReason column to StationeryRequests table if missing
IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'RejectionReason'
)
BEGIN
    ALTER TABLE StationeryRequests
    ADD RejectionReason NVARCHAR(500) NULL;
    
    PRINT 'Added RejectionReason column to StationeryRequests table';
END
ELSE
BEGIN
    PRINT 'RejectionReason column already exists in StationeryRequests table';
END

-- Add Category column to StationeryItems table if missing
IF NOT EXISTS (
    SELECT COLUMN_NAME 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'StationeryItems' AND COLUMN_NAME = 'Category'
)
BEGIN
    ALTER TABLE StationeryItems
    ADD Category NVARCHAR(50) NULL;
    
    PRINT 'Added Category column to StationeryItems table';
END
ELSE
BEGIN
    PRINT 'Category column already exists in StationeryItems table';
END

-- Add RequestItems table if it doesn't exist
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
    
    CREATE INDEX IX_RequestItems_RequestId ON RequestItems(RequestId);
    CREATE INDEX IX_RequestItems_ItemId ON RequestItems(ItemId);
    
    PRINT 'Created RequestItems table';
END
ELSE
BEGIN
    PRINT 'RequestItems table already exists';
END

PRINT 'Database migration completed successfully!';
