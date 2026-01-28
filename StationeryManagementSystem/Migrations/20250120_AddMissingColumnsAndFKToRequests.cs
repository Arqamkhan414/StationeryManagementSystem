using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StationeryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingColumnsAndFKToRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Check if columns exist before adding
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'WithdrawnAt')
                BEGIN
                    ALTER TABLE StationeryRequests ADD WithdrawnAt DATETIME2 NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationRequestedAt')
                BEGIN
                    ALTER TABLE StationeryRequests ADD CancellationRequestedAt DATETIME2 NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledAt')
                BEGIN
                    ALTER TABLE StationeryRequests ADD CancelledAt DATETIME2 NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancelledByEmployeeNo')
                BEGIN
                    ALTER TABLE StationeryRequests ADD CancelledByEmployeeNo INT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'StationeryRequests' AND COLUMN_NAME = 'CancellationReason')
                BEGIN
                    ALTER TABLE StationeryRequests ADD CancellationReason NVARCHAR(500) NULL;
                END
            ");

            // Add FK constraint for CancelledBy if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
                    WHERE CONSTRAINT_TYPE = 'FOREIGN KEY' AND CONSTRAINT_NAME = 'FK_StationeryRequests_CancelledBy')
                BEGIN
                    ALTER TABLE StationeryRequests 
                    ADD CONSTRAINT FK_StationeryRequests_CancelledBy 
                    FOREIGN KEY (CancelledByEmployeeNo) REFERENCES Users(EmployeeNo) ON DELETE RESTRICT;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
                    WHERE CONSTRAINT_TYPE = 'FOREIGN KEY' AND CONSTRAINT_NAME = 'FK_StationeryRequests_CancelledBy')
                BEGIN
                    ALTER TABLE StationeryRequests DROP CONSTRAINT FK_StationeryRequests_CancelledBy;
                END
            ");

            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "CancelledByEmployeeNo",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "CancellationRequestedAt",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "WithdrawnAt",
                table: "StationeryRequests");
        }
    }
}
