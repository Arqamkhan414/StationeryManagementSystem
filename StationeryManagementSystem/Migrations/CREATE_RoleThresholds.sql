-- ============================================
-- ROLE THRESHOLDS TABLE CREATION & SEEDING
-- ============================================

USE StationeryDB;
GO

PRINT '====== CREATING RoleThresholds TABLE ======';

-- Drop existing table if exists
IF EXISTS (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'RoleThresholds')
BEGIN
    PRINT 'Dropping existing RoleThresholds table...';
    DROP TABLE RoleThresholds;
    PRINT '? Existing table dropped';
END

GO

-- Create RoleThresholds table
CREATE TABLE RoleThresholds (
    ThresholdId INT PRIMARY KEY IDENTITY(1,1),
    Role NVARCHAR(20) NOT NULL UNIQUE,
    MaxAmount DECIMAL(10, 2) NOT NULL,
    Description NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);

PRINT '? RoleThresholds table created successfully';

GO

-- Create index on Role for faster lookups
CREATE UNIQUE INDEX IX_RoleThresholds_Role ON RoleThresholds(Role);
PRINT '? Unique index on Role created';

GO

PRINT '';
PRINT '====== SEEDING DEFAULT ROLE THRESHOLDS ======';

-- Insert default role thresholds
INSERT INTO RoleThresholds (Role, MaxAmount, Description, CreatedAt)
VALUES 
    ('Engineer', 5000.00, 'Engineer - Maximum request amount ?5,000', GETDATE()),
    ('Manager', 20000.00, 'Manager - Maximum request amount ?20,000', GETDATE()),
    ('BusinessManager', 50000.00, 'Business Manager - Maximum request amount ?50,000', GETDATE()),
    ('MD', 100000.00, 'Managing Director - Maximum request amount ?100,000', GETDATE()),
    ('Admin', 999999.99, 'Admin - Unlimited request amount', GETDATE());

PRINT '? Default role thresholds inserted';

GO

-- Verify the data
PRINT '';
PRINT '====== VERIFICATION ======';
SELECT * FROM RoleThresholds ORDER BY MaxAmount DESC;

PRINT '';
PRINT '====== SETUP COMPLETE ======';
PRINT 'RoleThresholds table is ready for use!';
