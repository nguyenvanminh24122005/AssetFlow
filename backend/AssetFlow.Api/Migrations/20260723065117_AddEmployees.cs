// Ghi chú: using nhập namespace System để dùng các kiểu dữ liệu bên trong.
using System;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore.Migrations để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Migrations.
namespace AssetFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployees : Migration
    {
        /// <inheritdoc />
        // Ghi chú: Áp dụng thay đổi mới vào cấu trúc database.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                // Ghi chú: => tạo biểu thức lambda; tên bên trái đại diện cho từng phần tử đang xét.
                columns: table => new
                {
                    // Ghi chú: Gán trường Id cho đối tượng kết quả.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
                    EmployeeCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    // Ghi chú: Gán trường FullName cho đối tượng kết quả.
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    // Ghi chú: Gán trường Email cho đối tượng kết quả.
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    // Ghi chú: Gán trường PhoneNumber cho đối tượng kết quả.
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    // Ghi chú: Gán trường Department cho đối tượng kết quả.
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    // Ghi chú: Gán trường Position cho đối tượng kết quả.
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeCode",
                table: "Employees",
                column: "EmployeeCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_IsActive",
                table: "Employees",
                column: "IsActive");
        }

        /// <inheritdoc />
        // Ghi chú: Hoàn tác thay đổi đã thực hiện trong hàm Up.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
