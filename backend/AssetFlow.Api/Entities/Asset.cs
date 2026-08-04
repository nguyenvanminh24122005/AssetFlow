using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.Entities;

// Entity đại diện cho bảng tài sản trong SQL Server.
public class Asset
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã tài sản.
    [Required]
    [MaxLength(50)]
    public string AssetCode { get; set; } = string.Empty;

    // Tên hiển thị.
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    // Số serial của thiết bị.
    [MaxLength(100)]
    public string? SerialNumber { get; set; }

    // Hãng sản xuất.
    [MaxLength(100)]
    public string? Brand { get; set; }

    // Model của thiết bị.
    [MaxLength(100)]
    public string? Model { get; set; }

    // Ngày mua tài sản.
    public DateTime? PurchaseDate { get; set; }

    // Giá mua tài sản.
    [Column(TypeName = "decimal(18,2)")]
    public decimal? PurchasePrice { get; set; }

    // Ngày hết hạn bảo hành.
    public DateTime? WarrantyExpirationDate { get; set; }

    // Trạng thái hiện tại.
    public AssetStatus Status { get; set; } = AssetStatus.Available;

    // ID danh mục của tài sản.
    public int CategoryId { get; set; }

    // Đối tượng danh mục liên quan.
    public AssetCategory Category { get; set; } = null!;

    // Mô tả hoặc ghi chú thêm.
    [MaxLength(1000)]
    public string? Description { get; set; }

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Thời điểm cập nhật gần nhất.
    public DateTime? UpdatedAt { get; set; }
}