// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Entities.
namespace AssetFlow.Api.Entities;

// Ghi chú: Entity đại diện cho bảng nhân viên.
public class Employee
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(30)]
    // Ghi chú: Mã nhân viên, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string EmployeeCode { get; set; } = string.Empty;

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(150)]
    // Ghi chú: Họ tên đầy đủ của nhân viên.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string FullName { get; set; } = string.Empty;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(150)]
    // Ghi chú: Email của nhân viên; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Email { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(20)]
    // Ghi chú: Số điện thoại của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? PhoneNumber { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100)]
    // Ghi chú: Phòng ban của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Department { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100)]
    // Ghi chú: Chức vụ của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Position { get; set; }

    // Ghi chú: Cho biết bản ghi còn hoạt động hay đã ngừng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: Phần sau dấu = là giá trị mặc định khi Frontend không truyền.
    public bool IsActive { get; set; } = true;

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Ghi chú: Thời điểm cập nhật gần nhất; có thể chưa có.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? UpdatedAt { get; set; }
}
