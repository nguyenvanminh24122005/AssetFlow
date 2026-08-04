namespace AssetFlow.Api.DTOs.Employees;

// Chứa dữ liệu nhân viên trả về Frontend.
public class EmployeeResponseDto
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã nhân viên.
    public string EmployeeCode { get; set; } = string.Empty;

    // Họ và tên nhân viên.
    public string FullName { get; set; } = string.Empty;

    // Địa chỉ email.
    public string? Email { get; set; }

    // Số điện thoại.
    public string? PhoneNumber { get; set; }

    // Phòng ban.
    public string? Department { get; set; }

    // Chức vụ.
    public string? Position { get; set; }

    // Cho biết bản ghi còn hoạt động hay không.
    public bool IsActive { get; set; }

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; }

    // Thời điểm cập nhật gần nhất.
    public DateTime? UpdatedAt { get; set; }
}