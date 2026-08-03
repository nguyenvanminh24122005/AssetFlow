// Ghi chú: using nhập namespace AssetFlow.Api.Entities để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Entities;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Data.
namespace AssetFlow.Api.Data;

// Ghi chú: DbContext là cầu nối giữa Entity Framework Core và SQL Server.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetFlowDbContext : DbContext
{
    // Ghi chú: Constructor nhận cấu hình kết nối do Program.cs truyền vào.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetFlowDbContext(
        DbContextOptions<AssetFlowDbContext> options)
        : base(options)
    {
    }

    // Ghi chú: Thuộc tính AssetCategories lưu một phần dữ liệu của đối tượng.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();

    // Ghi chú: Thuộc tính Assets lưu một phần dữ liệu của đối tượng.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public DbSet<Asset> Assets => Set<Asset>();
    // Ghi chú: Thuộc tính Employees lưu một phần dữ liệu của đối tượng.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public DbSet<Employee> Employees =>
    Set<Employee>();
    // Ghi chú: Thuộc tính AssetHandovers lưu một phần dữ liệu của đối tượng.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public DbSet<AssetHandover> AssetHandovers =>
    Set<AssetHandover>();

    // Ghi chú: Thuộc tính AssetHandoverItems lưu một phần dữ liệu của đối tượng.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public DbSet<AssetHandoverItem> AssetHandoverItems =>
    Set<AssetHandoverItem>();

    // Ghi chú: Cấu hình index, khóa ngoại và quan hệ giữa các bảng.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AssetCategory>()
            // Ghi chú: => tạo biểu thức lambda; tên bên trái đại diện cho từng phần tử đang xét.
            .HasIndex(category => category.Code)
            .IsUnique();

        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.AssetCode)
            .IsUnique();

        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.SerialNumber)
            .IsUnique()
            .HasFilter("[SerialNumber] IS NOT NULL");

        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.Status);

        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.CategoryId);

        modelBuilder.Entity<Asset>()
            .HasOne(asset => asset.Category)
            .WithMany(category => category.Assets)
            .HasForeignKey(asset => asset.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.EmployeeCode)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.IsActive);
        modelBuilder.Entity<AssetHandover>()
            .HasIndex(handover => handover.HandoverCode)
            .IsUnique();

        modelBuilder.Entity<AssetHandover>()
            .HasIndex(handover => handover.EmployeeId);

        modelBuilder.Entity<AssetHandover>()
            .HasIndex(handover => handover.Status);

        modelBuilder.Entity<AssetHandover>()
            .HasOne(handover => handover.Employee)
            .WithMany()
            .HasForeignKey(handover => handover.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssetHandoverItem>()
            .HasIndex(item => new
            {
                item.AssetHandoverId,
                item.AssetId
            })
            .IsUnique();

        modelBuilder.Entity<AssetHandoverItem>()
            .HasOne(item => item.AssetHandover)
            .WithMany(handover => handover.Items)
            .HasForeignKey(item => item.AssetHandoverId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AssetHandoverItem>()
            .HasOne(item => item.Asset)
            .WithMany()
            .HasForeignKey(item => item.AssetId)
            .OnDelete(DeleteBehavior.Restrict);
            }
}
