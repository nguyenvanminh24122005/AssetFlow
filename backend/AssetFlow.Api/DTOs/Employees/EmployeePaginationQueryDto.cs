using System.ComponentModel.DataAnnotations;

namespace AssetFlow.Api.DTOs.Employees;

// Nhận điều kiện tìm kiếm, lọc và phân trang nhân viên.
public sealed class EmployeePaginationQueryDto
{
    // Từ khóa dùng để tìm kiếm.
    public string? Keyword { get; set; }

    // Phòng ban.
    public string? Department { get; set; }

    // Cho biết bản ghi còn hoạt động hay không.
    public bool? IsActive { get; set; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Số trang phải lớn hơn hoặc bằng 1."
    )]
    // Trang đang xem, mặc định là trang 1.
    public int PageNumber { get; set; } = 1;

    [Range(
        1,
        100,
        ErrorMessage = "Kích thước trang phải từ 1 đến 100."
    )]
    // Số bản ghi trong một trang.
    public int PageSize { get; set; } = 10;
}
