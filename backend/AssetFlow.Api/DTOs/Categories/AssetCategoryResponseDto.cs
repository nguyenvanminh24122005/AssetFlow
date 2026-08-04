namespace AssetFlow.Api.DTOs.Categories;

// Chứa dữ liệu danh mục trả về Frontend.
public class AssetCategoryResponseDto
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã danh mục.
    public string Code { get; set; } = string.Empty;

    // Tên hiển thị.
    public string Name { get; set; } = string.Empty;

    // Mô tả hoặc ghi chú thêm.
    public string? Description { get; set; }

    // Cho biết bản ghi còn hoạt động hay không.
    public bool IsActive { get; set; }

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; }

    // Số tài sản thuộc danh mục.
    public int AssetCount { get; set; }
}