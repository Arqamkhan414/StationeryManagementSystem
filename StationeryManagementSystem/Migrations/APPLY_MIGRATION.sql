-- SQL Script to create Notifications table and add missing columns
-- Run this against the StationeryManagementSystem database

-- Create Notifications table
CREATE TABLE [dbo].[Notifications] (
    [NotificationId] INT NOT NULL IDENTITY(1, 1),
    [EmployeeNo] INT NOT NULL,
    [Message] NVARCHAR(500) NOT NULL,
    [IsRead] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([NotificationId] ASC),
    CONSTRAINT [FK_Notifications_Users_EmployeeNo] FOREIGN KEY ([EmployeeNo]) 
        REFERENCES [dbo].[Users] ([EmployeeNo]) ON DELETE NO ACTION
);

-- Create index on Notifications
CREATE NONCLUSTERED INDEX [IX_Notifications_EmployeeNo] 
    ON [dbo].[Notifications] ([EmployeeNo] ASC);

-- Add unique index on Email (if not already exists)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Email')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_Email] 
        ON [dbo].[Users] ([Email] ASC);
END

-- Add missing columns to StationeryRequests (if not already exists)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
BEGIN
    ALTER TABLE [dbo].[StationeryRequests]
    ADD [WithdrawnAt] DATETIME2 NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
BEGIN
    ALTER TABLE [dbo].[StationeryRequests]
    ADD [CancellationRequestedAt] DATETIME2 NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
BEGIN
    ALTER TABLE [dbo].[StationeryRequests]
    ADD [CancelledAt] DATETIME2 NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
BEGIN
    ALTER TABLE [dbo].[StationeryRequests]
    ADD [CancelledByEmployeeNo] INT NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
BEGIN
    ALTER TABLE [dbo].[StationeryRequests]
    ADD [CancellationReason] NVARCHAR(500) NULL;
END

PRINT 'Migration completed successfully!'
PRINT 'Tables and columns created/updated.'
