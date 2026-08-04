namespace AssetFlow.Api.DTOs.Assets;

// Chứa dữ liệu tài sản trả về Frontend.
public class AssetResponseDto
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã tài sản.
    public string AssetCode { get; set; } = string.Empty;

    // Tên hiển thị.
    public string Name { get; set; } = string.Empty;

    // Số serial của thiết bị.
    public string? SerialNumber { get; set; }

    // Hãng sản xuất.
    public string? Brand { get; set; }

    // Model của thiết bị.
    public string? Model { get; set; }

    // Ngày mua tài sản.
    public DateTime? PurchaseDate { get; set; }

    // Giá mua tài sản.
    public decimal? PurchasePrice { get; set; }

    // Ngày hết hạn bảo hành.
    public DateTime? WarrantyExpirationDate { get; set; }

    // Giá trị số của trạng thái.
    public int StatusValue { get; set; }

    // Trạng thái hiện tại.
    public string Status { get; set; } = string.Empty;

    // ID danh mục của tài sản.
    public int CategoryId { get; set; }

    // Mã danh mục.
    public string CategoryCode { get; set; } = string.Empty;

    // Tên danh mục.
    public string CategoryName { get; set; } = string.Empty;

    // Mô tả hoặc ghi chú thêm.
    public string? Description { get; set; }

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; }

    // Thời điểm cập nhật gần nhất.
    public DateTime? UpdatedAt { get; set; }
}