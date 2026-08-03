// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Categories.
namespace AssetFlow.Api.DTOs.Categories;

// Ghi chú: Response DTO chứa các trường Backend trả về cho Frontend.
public class AssetCategoryResponseDto
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Mã ngắn dùng để nhận biết danh mục.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Code { get; set; } = string.Empty;

    // Ghi chú: Tên hiển thị của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Name { get; set; } = string.Empty;

    // Ghi chú: Mô tả bổ sung; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Description { get; set; }

    // Ghi chú: Cho biết bản ghi còn hoạt động hay đã ngừng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public bool IsActive { get; set; }

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; }

    // Ghi chú: Số tài sản đang thuộc danh mục.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int AssetCount { get; set; }
}
