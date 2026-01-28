using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StationeryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveAndRequestColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add IsActive to Users table
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Add Category to StationeryItems table
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "StationeryItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            // Add IsActive to StationeryItems table
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "StationeryItems",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Add ApprovedByEmployeeNo to StationeryRequests table
            migrationBuilder.AddColumn<int>(
                name: "ApprovedByEmployeeNo",
                table: "StationeryRequests",
                type: "int",
                nullable: true);

            // Add ApprovedAt to StationeryRequests table
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "StationeryRequests",
                type: "datetime2",
                nullable: true);

            // Add RejectionReason to StationeryRequests table
            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "StationeryRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            // Create RequestItems table
            migrationBuilder.CreateTable(
                name: "RequestItems",
                columns: table => new
                {
                    RequestItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    QuantityRequested = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestItems", x => x.RequestItemId);
                    table.ForeignKey(
                        name: "FK_RequestItems_StationeryItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "StationeryItems",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RequestItems_StationeryRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "StationeryRequests",
                        principalColumn: "RequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            // Add foreign key for ApprovedByEmployeeNo
            migrationBuilder.AddForeignKey(
                name: "FK_StationeryRequests_Users_ApprovedByEmployeeNo",
                table: "StationeryRequests",
                column: "ApprovedByEmployeeNo",
                principalTable: "Users",
                principalColumn: "EmployeeNo",
                onDelete: ReferentialAction.Restrict);

            // Create indexes for RequestItems
            migrationBuilder.CreateIndex(
                name: "IX_RequestItems_ItemId",
                table: "RequestItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestItems_RequestId",
                table: "RequestItems",
                column: "RequestId");

            // Create index for ApprovedByEmployeeNo
            migrationBuilder.CreateIndex(
                name: "IX_StationeryRequests_ApprovedByEmployeeNo",
                table: "StationeryRequests",
                column: "ApprovedByEmployeeNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop foreign key for ApprovedByEmployeeNo
            migrationBuilder.DropForeignKey(
                name: "FK_StationeryRequests_Users_ApprovedByEmployeeNo",
                table: "StationeryRequests");

            // Drop RequestItems table
            migrationBuilder.DropTable(
                name: "RequestItems");

            // Drop columns from StationeryRequests
            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "ApprovedByEmployeeNo",
                table: "StationeryRequests");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "StationeryRequests");

            // Drop columns from StationeryItems
            migrationBuilder.DropColumn(
                name: "Category",
                table: "StationeryItems");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "StationeryItems");

            // Drop IsActive from Users
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");
        }
    }
}
