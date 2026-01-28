-- FOREIGN KEY CONSTRAINT - FINAL COMPLETE FIX
-- This script fixes the FK_Users_Superior constraint issue completely

USE StationeryDB;
GO

PRINT '??????????????????????????????????????????????????????????????????????'
PRINT '?     FIXING FOREIGN KEY CONSTRAINT - FK_Users_Superior             ?'
PRINT '??????????????????????????????????????????????????????????????????????'
GO

BEGIN TRANSACTION;
BEGIN TRY

    -- STEP 1: Drop the problematic foreign key if it exists
    PRINT ''
    PRINT '[STEP 1] Removing problematic foreign key...'
    DECLARE @FKName NVARCHAR(200);
    
    SELECT @FKName = name 
    FROM sys.foreign_keys 
    WHERE parent_object_id = OBJECT_ID('Users') 
    AND referenced_object_id = OBJECT_ID('Users')
    AND name LIKE 'FK%';

    IF @FKName IS NOT NULL
    BEGIN
        DECLARE @DropSQL NVARCHAR(500) = 'ALTER TABLE Users DROP CONSTRAINT ' + @FKName;
        EXEC sp_executesql @DropSQL;
        PRINT '? Dropped constraint: ' + @FKName;
    END
    ELSE
    BEGIN
        PRINT '?? No self-referencing FK found to drop.';
    END

    -- STEP 2: Ensure EmployeeNo=0 exists as root admin
    PRINT ''
    PRINT '[STEP 2] Creating root admin (EmployeeNo=0) if needed...'
    IF NOT EXISTS (SELECT 1 FROM Users WHERE EmployeeNo = 0)
    BEGIN
        INSERT INTO Users (EmployeeNo, Name, Email, Role, PasswordHash, IsActive, SuperiorEmployeeNo, CreatedAt)
        VALUES (
            0,
            'System Root',
            'root@system.local',
            'Admin',
            '$2a$12$Y7Vu4r8tT5eR2wQ1sP9oM.NbC3dF6GtH8jK2L4mZ5xV9cB1nA0sD7fE', -- BCrypt: admin123
            1,
            NULL,
            GETDATE()
        );
        PRINT '? Root admin (EmployeeNo=0) created.';
    END
    ELSE
    BEGIN
        PRINT '? Root admin (EmployeeNo=0) already exists.';
    END

    -- STEP 3: Fix invalid superior references
    PRINT ''
    PRINT '[STEP 3] Fixing invalid superior references...'
    UPDATE Users 
    SET SuperiorEmployeeNo = NULL 
    WHERE SuperiorEmployeeNo IS NOT NULL 
    AND NOT EXISTS (
        SELECT 1 FROM Users s 
        WHERE s.EmployeeNo = Users.SuperiorEmployeeNo
    )
    AND EmployeeNo != 0;
    
    DECLARE @FixedCount INT = @@ROWCOUNT;
    PRINT '? Fixed ' + CAST(@FixedCount AS NVARCHAR) + ' invalid references (set to NULL).';

    -- STEP 4: Convert SuperiorEmployeeNo default from 0 to NULL for new users
    PRINT ''
    PRINT '[STEP 4] Updating column constraint...'
    
    -- Drop default if exists
    DECLARE @DefaultName NVARCHAR(200);
    SELECT @DefaultName = name 
    FROM sys.default_constraints 
    WHERE parent_object_id = OBJECT_ID('Users')
    AND OBJECT_NAME(parent_object_id) = 'Users'
    AND COL_NAME(parent_object_id, parent_column_id) = 'SuperiorEmployeeNo';
    
    IF @DefaultName IS NOT NULL
    BEGIN
        EXEC('ALTER TABLE Users DROP CONSTRAINT ' + @DefaultName);
        PRINT '? Dropped old default constraint on SuperiorEmployeeNo.';
    END

    -- Add new default (NULL instead of 0)
    ALTER TABLE Users
    ADD CONSTRAINT DF_Users_SuperiorEmployeeNo_NULL DEFAULT NULL FOR SuperiorEmployeeNo;
    PRINT '? Added new default: NULL';

    -- STEP 5: Create new self-referencing foreign key with proper settings
    PRINT ''
    PRINT '[STEP 5] Creating new foreign key constraint...'
    
    ALTER TABLE Users
    ADD CONSTRAINT FK_Users_Superior 
    FOREIGN KEY (SuperiorEmployeeNo) 
    REFERENCES Users(EmployeeNo)
    ON DELETE SET NULL
    ON UPDATE CASCADE;
    
    PRINT '? Created FK_Users_Superior with ON DELETE SET NULL and ON UPDATE CASCADE.';

    -- STEP 6: Verify the fix
    PRINT ''
    PRINT '[STEP 6] VERIFICATION - Current user relationships:'
    PRINT '????????????????????????????????????????????????????????????????????'
    SELECT 
        u.EmployeeNo,
        u.Name,
        u.SuperiorEmployeeNo,
        COALESCE(s.Name, 'NULL') AS SuperiorName,
        CASE 
            WHEN u.SuperiorEmployeeNo IS NULL THEN '? NULL (Valid)'
            WHEN s.EmployeeNo IS NOT NULL THEN '? Valid Reference'
            ELSE '? Invalid'
        END AS Status
    FROM Users u
    LEFT JOIN Users s ON u.SuperiorEmployeeNo = s.EmployeeNo
    ORDER BY u.EmployeeNo;

    COMMIT TRANSACTION;
    
    PRINT ''
    PRINT '??????????????????????????????????????????????????????????????????????'
    PRINT '?                  ? FIX COMPLETED SUCCESSFULLY!                   ?'
    PRINT '??????????????????????????????????????????????????????????????????????'
    PRINT ''
    PRINT 'You can now:'
    PRINT '  1. Create new users without foreign key errors'
    PRINT '  2. Set SuperiorEmployeeNo to NULL or a valid EmployeeNo'
    PRINT '  3. All existing invalid references have been fixed'
    PRINT ''
    PRINT 'KEY CHANGES:'
    PRINT '  • SuperiorEmployeeNo default changed from 0 to NULL'
    PRINT '  • New FK allows NULL values'
    PRINT '  • ON DELETE SET NULL ensures data integrity'
    PRINT '  • ON UPDATE CASCADE keeps references synchronized'

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    
    PRINT ''
    PRINT '? ERROR OCCURRED:'
    PRINT ERROR_MESSAGE();
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS NVARCHAR);
    PRINT ''
    PRINT 'Please contact database administrator.'
    
END CATCH
GO
