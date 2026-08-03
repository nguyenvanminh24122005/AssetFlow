// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Assets.
namespace AssetFlow.Api.DTOs.Assets;

// Ghi chú: Response DTO chứa các trường Backend trả về cho Frontend.
public class AssetResponseDto
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Mã tài sản, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string AssetCode { get; set; } = string.Empty;

    // Ghi chú: Tên hiển thị của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Name { get; set; } = string.Empty;

    // Ghi chú: Số serial của thiết bị; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? SerialNumber { get; set; }

    // Ghi chú: Hãng sản xuất của tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Brand { get; set; }

    // Ghi chú: Tên model của tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Model { get; set; }

    // Ghi chú: Ngày mua tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? PurchaseDate { get; set; }

    // Ghi chú: Giá mua tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public decimal? PurchasePrice { get; set; }

    // Ghi chú: Ngày hết hạn bảo hành.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? WarrantyExpirationDate { get; set; }

    // Ghi chú: Giá trị số của enum trạng thái để Frontend dễ sử dụng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int StatusValue { get; set; }

    // Ghi chú: Trạng thái hiện tại của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Status { get; set; } = string.Empty;

    // Ghi chú: Khóa ngoại trỏ tới danh mục của tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int CategoryId { get; set; }

    // Ghi chú: Mã danh mục trả về cho Frontend.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string CategoryCode { get; set; } = string.Empty;

    // Ghi chú: Tên danh mục trả về cho Frontend.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string CategoryName { get; set; } = string.Empty;

    // Ghi chú: Mô tả bổ sung; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Description { get; set; }

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; }

    // Ghi chú: Thời điểm cập nhật gần nhất; có thể chưa có.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? UpdatedAt { get; set; }
}
