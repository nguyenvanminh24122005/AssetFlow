// Ghi chú: using nhập namespace System để dùng các kiểu dữ liệu bên trong.
using System;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore.Migrations để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Migrations.
namespace AssetFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetHandovers : Migration
    {
        /// <inheritdoc />
        // Ghi chú: Áp dụng thay đổi mới vào cấu trúc database.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetHandovers",
                // Ghi chú: => tạo biểu thức lambda; tên bên trái đại diện cho từng phần tử đang xét.
                columns: table => new
                {
                    // Ghi chú: Gán trường Id cho đối tượng kết quả.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    // Ghi chú: Gán trường HandoverCode cho đối tượng kết quả.
                    HandoverCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    // Ghi chú: Gán trường EmployeeId cho đối tượng kết quả.
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường HandoverDate cho đối tượng kết quả.
                    HandoverDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    // Ghi chú: Gán trường Status cho đối tượng kết quả.
                    Status = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường Note cho đối tượng kết quả.
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetHandovers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetHandovers_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssetHandoverItems",
                columns: table => new
                {
                    // Ghi chú: Gán trường Id cho đối tượng kết quả.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    // Ghi chú: Gán trường AssetHandoverId cho đối tượng kết quả.
                    AssetHandoverId = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường AssetId cho đối tượng kết quả.
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường ConditionAtHandover cho đối tượng kết quả.
                    ConditionAtHandover = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường HandoverNote cho đối tượng kết quả.
                    HandoverNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    // Ghi chú: Gán trường ReturnedAt cho đối tượng kết quả.
                    ReturnedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    // Ghi chú: Gán trường ConditionAtReturn cho đối tượng kết quả.
                    ConditionAtReturn = table.Column<int>(type: "int", nullable: true),
                    // Ghi chú: Gán trường ReturnNote cho đối tượng kết quả.
                    ReturnNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetHandoverItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetHandoverItems_AssetHandovers_AssetHandoverId",
                        column: x => x.AssetHandoverId,
                        principalTable: "AssetHandovers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetHandoverItems_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetHandoverItems_AssetHandoverId_AssetId",
                table: "AssetHandoverItems",
                columns: new[] { "AssetHandoverId", "AssetId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetHandoverItems_AssetId",
                table: "AssetHandoverItems",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetHandovers_EmployeeId",
                table: "AssetHandovers",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetHandovers_HandoverCode",
                table: "AssetHandovers",
                column: "HandoverCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetHandovers_Status",
                table: "AssetHandovers",
                column: "Status");
        }

        /// <inheritdoc />
        // Ghi chú: Hoàn tác thay đổi đã thực hiện trong hàm Up.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetHandoverItems");

            migrationBuilder.DropTable(
                name: "AssetHandovers");
        }
    }
}
