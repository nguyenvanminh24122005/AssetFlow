// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Employees.
namespace AssetFlow.Api.DTOs.Employees;

// Ghi chú: Request DTO nhận đúng các trường Frontend gửi khi cập nhật.
public class UpdateEmployeeDto
{
    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Mã nhân viên là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        30,
        ErrorMessage = "Mã nhân viên không được vượt quá 30 ký tự."
    )]
    // Ghi chú: Mã nhân viên, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string EmployeeCode { get; set; } = string.Empty;

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Họ tên nhân viên là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        150,
        ErrorMessage = "Họ tên không được vượt quá 150 ký tự."
    )]
    // Ghi chú: Họ tên đầy đủ của nhân viên.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string FullName { get; set; } = string.Empty;

    // Ghi chú: Kiểm tra dữ liệu có đúng định dạng email hay không.
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        150,
        ErrorMessage = "Email không được vượt quá 150 ký tự."
    )]
    // Ghi chú: Email của nhân viên; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Email { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        20,
        ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự."
    )]
    // Ghi chú: Số điện thoại của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? PhoneNumber { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        100,
        ErrorMessage = "Tên phòng ban không được vượt quá 100 ký tự."
    )]
    // Ghi chú: Phòng ban của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Department { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        100,
        ErrorMessage = "Chức vụ không được vượt quá 100 ký tự."
    )]
    // Ghi chú: Chức vụ của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Position { get; set; }

    // Ghi chú: Cho biết bản ghi còn hoạt động hay đã ngừng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public bool IsActive { get; set; }
}
