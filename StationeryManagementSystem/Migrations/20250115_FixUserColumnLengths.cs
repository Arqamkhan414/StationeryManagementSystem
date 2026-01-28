using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StationeryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixUserColumnLengths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix Email column - increase from 25 to 256 characters
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                collation: "SQL_Latin1_General_CP1_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25,
                oldNullable: true);

            // Fix Role column - increase from 20 to 50 characters and make NOT NULL
            // First ensure no NULL values
            migrationBuilder.Sql("UPDATE Users SET Role = 'Employee' WHERE Role IS NULL;");
            
            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Employee",
                collation: "SQL_Latin1_General_CP1_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            // Fix CreatedAt column - ensure NOT NULL with default
            migrationBuilder.Sql("UPDATE Users SET CreatedAt = GETDATE() WHERE CreatedAt IS NULL;");
            
            migrationBuilder.AlterColumn<System.DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(System.DateTime),
                oldType: "datetime2",
                oldNullable: true);

            // Add default constraint for SuperiorEmployeeNo if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE 
                              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'SuperiorEmployeeNo')
                BEGIN
                    ALTER TABLE Users 
                    ADD CONSTRAINT DF_Users_SuperiorEmployeeNo DEFAULT 0 FOR SuperiorEmployeeNo;
                END
            ");

            // Add default constraint for IsActive if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE 
                              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsActive')
                BEGIN
                    ALTER TABLE Users 
                    ADD CONSTRAINT DF_Users_IsActive DEFAULT 1 FOR IsActive;
                END
            ");

            // Add default constraint for CreatedAt if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE 
                              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreatedAt')
                BEGIN
                    ALTER TABLE Users 
                    ADD CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE() FOR CreatedAt;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove constraints if they were added
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE 
                          WHERE TABLE_NAME = 'Users' AND CONSTRAINT_NAME = 'DF_Users_SuperiorEmployeeNo')
                BEGIN
                    ALTER TABLE Users DROP CONSTRAINT DF_Users_SuperiorEmployeeNo;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE 
                          WHERE TABLE_NAME = 'Users' AND CONSTRAINT_NAME = 'DF_Users_IsActive')
                BEGIN
                    ALTER TABLE Users DROP CONSTRAINT DF_Users_IsActive;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE 
                          WHERE TABLE_NAME = 'Users' AND CONSTRAINT_NAME = 'DF_Users_CreatedAt')
                BEGIN
                    ALTER TABLE Users DROP CONSTRAINT DF_Users_CreatedAt;
                END
            ");

            // Revert Email column
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            // Revert Role column
            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Employee");

            // Revert CreatedAt column
            migrationBuilder.AlterColumn<System.DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(System.DateTime),
                oldType: "datetime2");
        }
    }
}
