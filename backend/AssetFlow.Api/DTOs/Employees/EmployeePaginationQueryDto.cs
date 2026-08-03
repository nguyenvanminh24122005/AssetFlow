// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Employees.
namespace AssetFlow.Api.DTOs.Employees;

// Ghi chú: Query DTO nhận từ khóa, bộ lọc và thông tin phân trang từ URL.
// Ghi chú: sealed nghĩa là không cho lớp khác kế thừa lớp này.
public sealed class EmployeePaginationQueryDto
{
    // Ghi chú: Từ khóa dùng để tìm kiếm.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Keyword { get; set; }

    // Ghi chú: Phòng ban của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Department { get; set; }

    // Ghi chú: Cho biết bản ghi còn hoạt động hay đã ngừng.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public bool? IsActive { get; set; }

    // Ghi chú: Giới hạn giá trị trong khoảng hợp lệ.
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Số trang phải lớn hơn hoặc bằng 1."
    )]
    // Ghi chú: Số thứ tự của trang đang xem.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: Phần sau dấu = là giá trị mặc định khi Frontend không truyền.
    public int PageNumber { get; set; } = 1;

    // Ghi chú: Giới hạn giá trị trong khoảng hợp lệ.
    [Range(
        1,
        100,
        ErrorMessage = "Kích thước trang phải từ 1 đến 100."
    )]
    // Ghi chú: Số bản ghi tối đa trên một trang.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: Phần sau dấu = là giá trị mặc định khi Frontend không truyền.
    public int PageSize { get; set; } = 10;
}
