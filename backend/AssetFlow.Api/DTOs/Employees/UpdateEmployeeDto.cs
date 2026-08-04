using System.ComponentModel.DataAnnotations;

namespace AssetFlow.Api.DTOs.Employees;

// Nhận dữ liệu khi sửa nhân viên.
public class UpdateEmployeeDto
{
    [Required(ErrorMessage = "Mã nhân viên là bắt buộc.")]
    [MaxLength(
        30,
        ErrorMessage = "Mã nhân viên không được vượt quá 30 ký tự."
    )]
    // Mã nhân viên.
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên nhân viên là bắt buộc.")]
    [MaxLength(
        150,
        ErrorMessage = "Họ tên không được vượt quá 150 ký tự."
    )]
    // Họ và tên nhân viên.
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [MaxLength(
        150,
        ErrorMessage = "Email không được vượt quá 150 ký tự."
    )]
    // Địa chỉ email.
    public string? Email { get; set; }

    [MaxLength(
        20,
        ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự."
    )]
    // Số điện thoại.
    public string? PhoneNumber { get; set; }

    [MaxLength(
        100,
        ErrorMessage = "Tên phòng ban không được vượt quá 100 ký tự."
    )]
    // Phòng ban.
    public string? Department { get; set; }

    [MaxLength(
        100,
        ErrorMessage = "Chức vụ không được vượt quá 100 ký tự."
    )]
    // Chức vụ.
    public string? Position { get; set; }

    // Cho biết bản ghi còn hoạt động hay không.
    public bool IsActive { get; set; }
}