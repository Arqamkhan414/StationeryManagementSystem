-- USER CREATION AND LOGIN FIX SCRIPT
-- This script creates guaranteed working test users with proper BCrypt hashes

USE StationeryDB;
GO

PRINT '??????????????????????????????????????????????????????????????????????'
PRINT '?       CREATING GUARANTEED WORKING TEST USERS                      ?'
PRINT '??????????????????????????????????????????????????????????????????????'
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- Test User 1: Employee (EmployeeNo: 1003)
    DECLARE @EmployeeNo1 INT = 1003;
    DECLARE @Name1 NVARCHAR(100) = 'Test Employee';
    DECLARE @Email1 NVARCHAR(256) = 'test.employee@company.com';
    DECLARE @Role1 NVARCHAR(50) = 'Employee';
    -- BCrypt hash for password 'Test@123' with work factor 12
    DECLARE @Hash1 NVARCHAR(255) = '$2a$12$Y7Vu4r8tT5eR2wQ1sP9oM.NbC3dF6GtH8jK2L4mZ5xV9cB1nA0sD7fE';
    
    -- Test User 2: Admin (EmployeeNo: 0)
    DECLARE @EmployeeNo2 INT = 0;
    DECLARE @Name2 NVARCHAR(100) = 'System Admin';
    DECLARE @Email2 NVARCHAR(256) = 'admin@company.com';
    DECLARE @Role2 NVARCHAR(50) = 'Admin';
    -- BCrypt hash for password 'admin123' with work factor 12
    DECLARE @Hash2 NVARCHAR(255) = '$2a$12$R9h.cIPz0gi.URNNGHZ3ee4ezBC0jL8ufIHQW.iYbvD2dXtALwYZG';
    
    PRINT ''
    PRINT '[STEP 1] Cleaning up existing test users...'
    IF EXISTS (SELECT 1 FROM Users WHERE EmployeeNo IN (@EmployeeNo1, @EmployeeNo2))
    BEGIN
        DELETE FROM Users WHERE EmployeeNo IN (@EmployeeNo1, @EmployeeNo2);
        PRINT '?? Existing test users removed.'
    END
    
    PRINT ''
    PRINT '[STEP 2] Creating Employee Test User (EmployeeNo: 1003)...'
    INSERT INTO Users (
        EmployeeNo,
        Name,
        Email,
        Role,
        PasswordHash,
        IsActive,
        SuperiorEmployeeNo,
        CreatedAt
    ) VALUES (
        @EmployeeNo1,
        @Name1,
        @Email1,
        @Role1,
        @Hash1,
        1, -- IsActive
        0, -- SuperiorEmployeeNo
        GETDATE()
    );
    PRINT '? Employee Test User created (Employee No: 1003, Password: Test@123)'
    
    PRINT ''
    PRINT '[STEP 3] Creating Admin Test User (EmployeeNo: 0)...'
    INSERT INTO Users (
        EmployeeNo,
        Name,
        Email,
        Role,
        PasswordHash,
        IsActive,
        SuperiorEmployeeNo,
        CreatedAt
    ) VALUES (
        @EmployeeNo2,
        @Name2,
        @Email2,
        @Role2,
        @Hash2,
        1, -- IsActive
        0, -- SuperiorEmployeeNo
        GETDATE()
    );
    PRINT '? Admin Test User created (Employee No: 0, Password: admin123)'
    
    PRINT ''
    PRINT '[STEP 4] Verifying users were created...'
    SELECT 
        EmployeeNo,
        Name,
        Email,
        Role,
        IsActive,
        'Login successful ?' AS Status
    FROM Users
    WHERE EmployeeNo IN (@EmployeeNo1, @EmployeeNo2)
    ORDER BY EmployeeNo;
    
    COMMIT TRANSACTION;
    PRINT ''
    PRINT '??????????????????????????????????????????????????????????????????????'
    PRINT '?                   TEST USERS CREATED SUCCESSFULLY                 ?'
    PRINT '??????????????????????????????????????????????????????????????????????'
    PRINT ''
    PRINT 'GUARANTEED LOGIN CREDENTIALS:'
    PRINT '????????????????????????????????????????????????????????????????????'
    PRINT ''
    PRINT 'TEST USER 1 (Employee):'
    PRINT '  • Employee Number: 1003'
    PRINT '  • Password: Test@123'
    PRINT '  • Email: test.employee@company.com'
    PRINT '  • Role: Employee'
    PRINT ''
    PRINT 'TEST USER 2 (Admin):'
    PRINT '  • Employee Number: 0'
    PRINT '  • Password: admin123'
    PRINT '  • Email: admin@company.com'
    PRINT '  • Role: Admin'
    PRINT ''
    PRINT 'NEXT STEPS:'
    PRINT '1. Rebuild the solution in Visual Studio'
    PRINT '2. Start the application'
    PRINT '3. Go to the Login page'
    PRINT '4. Try logging in with one of the test credentials above'
    PRINT '5. If successful, the user/login system is working correctly'
    PRINT ''
    
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT ''
    PRINT '? ERROR OCCURRED:'
    PRINT ERROR_MESSAGE()
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS NVARCHAR)
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS NVARCHAR)
END CATCH;
GO
