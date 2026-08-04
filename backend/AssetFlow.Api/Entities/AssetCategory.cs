using System.ComponentModel.DataAnnotations;

namespace AssetFlow.Api.Entities;

// Entity đại diện cho bảng danh mục tài sản.
public class AssetCategory
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã danh mục.
    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    // Tên hiển thị.
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Mô tả hoặc ghi chú thêm.
    [MaxLength(500)]
    public string? Description { get; set; }

    // Cho biết bản ghi còn hoạt động hay không.
    public bool IsActive { get; set; } = true;

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Danh sách tài sản thuộc danh mục.
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}