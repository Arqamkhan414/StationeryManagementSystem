using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StationeryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationsAndMissingColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create Notifications table
            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeNo = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_EmployeeNo",
                        column: x => x.EmployeeNo,
                        principalTable: "Users",
                        principalColumn: "EmployeeNo",
                        onDelete: ReferentialAction.Restrict);
                });

            // Create index on Notifications
            migrationBuilder.CreateIndex(
                name: "IX_Notifications_EmployeeNo",
                table: "Notifications",
                column: "EmployeeNo");

            // Add unique index on Email
            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            // Add missing columns to StationeryRequests
            migrationBuilder.AddColumn<DateTime>(
                name: "WithdrawnAt",
                table: "StationeryRequests",
                type: "datetime2",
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

            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "StationeryRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop Notifications table
            migrationBuilder.DropTable(
                name: "Notifications");

            // Drop unique index on Email
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            // Drop columns from StationeryRequests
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
