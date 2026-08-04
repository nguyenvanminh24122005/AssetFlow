using System.ComponentModel.DataAnnotations;

namespace AssetFlow.Api.Entities;

// Entity đại diện cho bảng nhân viên.
public class Employee
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã nhân viên.
    [Required]
    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    // Họ và tên nhân viên.
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    // Địa chỉ email.
    [MaxLength(150)]
    public string? Email { get; set; }

    // Số điện thoại.
    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    // Phòng ban.
    [MaxLength(100)]
    public string? Department { get; set; }

    // Chức vụ.
    [MaxLength(100)]
    public string? Position { get; set; }

    // Cho biết bản ghi còn hoạt động hay không.
    public bool IsActive { get; set; } = true;

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Thời điểm cập nhật gần nhất.
    public DateTime? UpdatedAt { get; set; }
}