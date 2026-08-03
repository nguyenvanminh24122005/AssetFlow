// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Categories.
namespace AssetFlow.Api.DTOs.Categories;

// Ghi chú: Request DTO nhận đúng các trường Frontend gửi khi cập nhật.
public class UpdateAssetCategoryDto
{
    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Mã danh mục là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(30, ErrorMessage = "Mã danh mục không được vượt quá 30 ký tự.")]
    // Ghi chú: Mã ngắn dùng để nhận biết danh mục.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Code { get; set; } = string.Empty;

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Tên danh mục là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự.")]
    // Ghi chú: Tên hiển thị của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Name { get; set; } = string.Empty;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    // Ghi chú: Mô tả bổ sung; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Description { get; set; }

    // Ghi chú: Cho biết bản ghi còn hoạt động hay đã ngừng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public bool IsActive { get; set; }
}
