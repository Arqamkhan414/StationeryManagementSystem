using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StationeryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddCancellationFieldsToStationeryRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add missing columns to StationeryRequests table
            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "StationeryRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancellationRequestedAt",
                table: "StationeryRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAt",
                table: "StationeryRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CancelledByEmployeeNo",
                table: "StationeryRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WithdrawnAt",
                table: "StationeryRequests",
                type: "datetime2",
                nullable: true);

            // Add foreign key constraint for CancelledByEmployeeNo
            migrationBuilder.AddForeignKey(
                name: "FK_StationeryRequests_Users_CancelledByEmployeeNo",
                table: "StationeryRequests",
                column: "CancelledByEmployeeNo",
                principalTable: "Users",
                principalColumn: "EmployeeNo",
                onDelete: ReferentialAction.Restrict);

            // Add index for CancelledByEmployeeNo
            migrationBuilder.CreateIndex(
                name: "IX_StationeryRequests_CancelledByEmployeeNo",
                table: "StationeryRequests",
                column: "CancelledByEmployeeNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop foreign key constraint
            migrationBuilder.DropForeignKey(
                name: "FK_StationeryRequests_Users_CancelledByEmployeeNo",
                table: "StationeryRequests");

            // Drop index
            migrationBuilder.DropIndex(
                name: "IX_StationeryRequests_CancelledByEmployeeNo",
                table: "StationeryRequests");

            // Drop columns
            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "CancellationRequestedAt",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "CancelledByEmployeeNo",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "WithdrawnAt",
                table: "StationeryRequests");
        }
    }
}
