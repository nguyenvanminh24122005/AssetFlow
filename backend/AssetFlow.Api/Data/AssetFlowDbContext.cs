using AssetFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssetFlow.Api.Data;

// DbContext là cầu nối giữa Service, Entity Framework Core và SQL Server.
public class AssetFlowDbContext : DbContext
{
    // Nhận cấu hình kết nối được đăng ký trong Program.cs.
    public AssetFlowDbContext(
        DbContextOptions<AssetFlowDbContext> options)
        : base(options)
    {
    }

    // Đại diện cho bảng danh mục tài sản.
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();

    // Đại diện cho bảng tài sản.
    public DbSet<Asset> Assets => Set<Asset>();
    // Đại diện cho bảng nhân viên.
    public DbSet<Employee> Employees =>
    Set<Employee>();
    // Đại diện cho bảng phiếu bàn giao.
    public DbSet<AssetHandover> AssetHandovers =>
    Set<AssetHandover>();

    // Đại diện cho bảng chi tiết từng tài sản trong phiếu.
    public DbSet<AssetHandoverItem> AssetHandoverItems =>
    Set<AssetHandoverItem>();

    // Cấu hình index, khóa ngoại và quan hệ giữa các bảng.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Không cho trùng mã danh mục.
        modelBuilder.Entity<AssetCategory>()
            .HasIndex(category => category.Code)
            .IsUnique();

        // Không cho trùng mã tài sản.
        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.AssetCode)
            .IsUnique();

        // Serial có dữ liệu thì không được trùng.
        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.SerialNumber)
            .IsUnique()
            .HasFilter("[SerialNumber] IS NOT NULL");

        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.Status);

        modelBuilder.Entity<Asset>()
            .HasIndex(asset => asset.CategoryId);

        // Một danh mục có nhiều tài sản; không xóa danh mục đang được dùng.
        modelBuilder.Entity<Asset>()
            .HasOne(asset => asset.Category)
            .WithMany(category => category.Assets)
            .HasForeignKey(asset => asset.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Không cho trùng mã nhân viên.
        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.EmployeeCode)
            .IsUnique();

        // Email có dữ liệu thì không được trùng.
        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.IsActive);
        // Không cho trùng mã phiếu bàn giao.
        modelBuilder.Entity<AssetHandover>()
            .HasIndex(handover => handover.HandoverCode)
            .IsUnique();

        modelBuilder.Entity<AssetHandover>()
            .HasIndex(handover => handover.EmployeeId);

        modelBuilder.Entity<AssetHandover>()
            .HasIndex(handover => handover.Status);

        // Một nhân viên có thể nhận nhiều phiếu; không xóa nhân viên đang được tham chiếu.
        modelBuilder.Entity<AssetHandover>()
            .HasOne(handover => handover.Employee)
            .WithMany()
            .HasForeignKey(handover => handover.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Không cho một tài sản xuất hiện hai lần trong cùng một phiếu.
        modelBuilder.Entity<AssetHandoverItem>()
            .HasIndex(item => new
            {
                item.AssetHandoverId,
                item.AssetId
            })
            .IsUnique();

        // Xóa phiếu thì các dòng chi tiết của phiếu cũng bị xóa.
        modelBuilder.Entity<AssetHandoverItem>()
            .HasOne(item => item.AssetHandover)
            .WithMany(handover => handover.Items)
            .HasForeignKey(item => item.AssetHandoverId)
            .OnDelete(DeleteBehavior.Cascade);

        // Không xóa tài sản nếu lịch sử bàn giao vẫn tham chiếu tới nó.
        modelBuilder.Entity<AssetHandoverItem>()
            .HasOne(item => item.Asset)
            .WithMany()
            .HasForeignKey(item => item.AssetId)
            .OnDelete(DeleteBehavior.Restrict);
            }
}