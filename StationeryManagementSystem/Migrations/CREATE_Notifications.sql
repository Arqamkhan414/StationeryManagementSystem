-- ============================================
-- CREATE NOTIFICATIONS TABLE
-- ============================================

USE StationeryDB;
GO

PRINT '====== CREATING NOTIFICATIONS TABLE ======';

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Notifications')
BEGIN
    CREATE TABLE Notifications (
        NotificationId INT PRIMARY KEY IDENTITY(1,1),
        UserEmployeeNo INT NOT NULL,
        Message NVARCHAR(500) NOT NULL,
        IsRead BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );

    PRINT '? Notifications table created';

    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users 
        FOREIGN KEY (UserEmployeeNo) REFERENCES Users(EmployeeNo) ON DELETE CASCADE;
        
        PRINT '? Foreign key constraint added';
    END

    CREATE INDEX IX_Notifications_UserEmployeeNo ON Notifications(UserEmployeeNo);
    CREATE INDEX IX_Notifications_IsRead ON Notifications(IsRead);
    CREATE INDEX IX_Notifications_CreatedAt ON Notifications(CreatedAt);

    PRINT '? Indexes created';
END
ELSE
BEGIN
    PRINT '? Notifications table already exists';
    
    IF NOT EXISTS (
        SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE TABLE_NAME = 'Notifications' AND CONSTRAINT_NAME = 'FK_Notifications_Users'
    )
    BEGIN
        ALTER TABLE Notifications
        ADD CONSTRAINT FK_Notifications_Users 
        FOREIGN KEY (UserEmployeeNo) REFERENCES Users(EmployeeNo) ON DELETE CASCADE;
        
        PRINT '? Foreign key constraint added to existing table';
    END
END

GO

PRINT '====== NOTIFICATIONS TABLE SETUP COMPLETE ======';
