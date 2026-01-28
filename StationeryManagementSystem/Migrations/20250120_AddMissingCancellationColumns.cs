using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StationeryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingCancellationColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_StationeryRequests_CancelledByEmployeeNo",
                table: "StationeryRequests",
                column: "CancelledByEmployeeNo");

            migrationBuilder.AddForeignKey(
                name: "FK_StationeryRequests_Users_CancelledByEmployeeNo",
                table: "StationeryRequests",
                column: "CancelledByEmployeeNo",
                principalTable: "Users",
                principalColumn: "EmployeeNo",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StationeryRequests_Users_CancelledByEmployeeNo",
                table: "StationeryRequests");

            migrationBuilder.DropIndex(
                name: "IX_StationeryRequests_CancelledByEmployeeNo",
                table: "StationeryRequests");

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
