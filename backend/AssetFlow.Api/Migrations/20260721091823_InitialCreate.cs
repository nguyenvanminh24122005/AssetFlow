// Ghi chú: using nhập namespace System để dùng các kiểu dữ liệu bên trong.
using System;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore.Migrations để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Migrations.
namespace AssetFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        // Ghi chú: Áp dụng thay đổi mới vào cấu trúc database.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetCategories",
                // Ghi chú: => tạo biểu thức lambda; tên bên trái đại diện cho từng phần tử đang xét.
                columns: table => new
                {
                    // Ghi chú: Gán trường Id cho đối tượng kết quả.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    // Ghi chú: Gán trường Code cho đối tượng kết quả.
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    // Ghi chú: Gán trường Name cho đối tượng kết quả.
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    // Ghi chú: Gán trường Description cho đối tượng kết quả.
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    // Ghi chú: Gán trường Id cho đối tượng kết quả.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
                    AssetCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    // Ghi chú: Gán trường Name cho đối tượng kết quả.
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
                    SerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    // Ghi chú: Gán trường Brand cho đối tượng kết quả.
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    // Ghi chú: Gán trường Model cho đối tượng kết quả.
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    // Ghi chú: Gán trường PurchaseDate cho đối tượng kết quả.
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    // Ghi chú: Gán trường PurchasePrice cho đối tượng kết quả.
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    // Ghi chú: Gán trường WarrantyExpirationDate cho đối tượng kết quả.
                    WarrantyExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    // Ghi chú: Gán trường Status cho đối tượng kết quả.
                    Status = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường CategoryId cho đối tượng kết quả.
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    // Ghi chú: Gán trường Description cho đối tượng kết quả.
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assets_AssetCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetCategories_Code",
                table: "AssetCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetCode",
                table: "Assets",
                column: "AssetCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CategoryId",
                table: "Assets",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_SerialNumber",
                table: "Assets",
                column: "SerialNumber",
                unique: true,
                filter: "[SerialNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_Status",
                table: "Assets",
                column: "Status");
        }

        /// <inheritdoc />
        // Ghi chú: Hoàn tác thay đổi đã thực hiện trong hàm Up.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "AssetCategories");
        }
    }
}
