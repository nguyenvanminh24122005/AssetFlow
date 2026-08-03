// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Assets.
namespace AssetFlow.Api.DTOs.Assets;

// Ghi chú: Request DTO nhận đúng các trường Frontend gửi khi cập nhật.
public class UpdateAssetDto
{
    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Mã tài sản là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(50, ErrorMessage = "Mã tài sản không được vượt quá 50 ký tự.")]
    // Ghi chú: Mã tài sản, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string AssetCode { get; set; } = string.Empty;

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Tên tài sản là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(200, ErrorMessage = "Tên tài sản không được vượt quá 200 ký tự.")]
    // Ghi chú: Tên hiển thị của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Name { get; set; } = string.Empty;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100, ErrorMessage = "Serial Number không được vượt quá 100 ký tự.")]
    // Ghi chú: Số serial của thiết bị; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? SerialNumber { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100, ErrorMessage = "Tên hãng không được vượt quá 100 ký tự.")]
    // Ghi chú: Hãng sản xuất của tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Brand { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100, ErrorMessage = "Model không được vượt quá 100 ký tự.")]
    // Ghi chú: Tên model của tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Model { get; set; }

    // Ghi chú: Ngày mua tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? PurchaseDate { get; set; }

    // Ghi chú: Giới hạn giá trị trong khoảng hợp lệ.
    [Range(
        typeof(decimal),
        "0",
        "9999999999999999",
        ErrorMessage = "Giá mua không được nhỏ hơn 0."
    )]
    // Ghi chú: Giá mua tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public decimal? PurchasePrice { get; set; }

    // Ghi chú: Ngày hết hạn bảo hành.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? WarrantyExpirationDate { get; set; }

    // Ghi chú: Giới hạn giá trị trong khoảng hợp lệ.
    [Range(1, int.MaxValue, ErrorMessage = "Danh mục tài sản không hợp lệ.")]
    // Ghi chú: Khóa ngoại trỏ tới danh mục của tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int CategoryId { get; set; }

    // Ghi chú: Chỉ chấp nhận giá trị thuộc enum được chỉ định.
    [EnumDataType(
        typeof(AssetStatus),
        ErrorMessage = "Trạng thái tài sản không hợp lệ."
    )]
    // Ghi chú: Trạng thái hiện tại của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetStatus Status { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự.")]
    // Ghi chú: Mô tả bổ sung; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Description { get; set; }
}
