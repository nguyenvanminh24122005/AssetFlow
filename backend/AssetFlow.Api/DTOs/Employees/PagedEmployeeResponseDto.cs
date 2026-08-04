namespace AssetFlow.Api.DTOs.Employees;

// Chứa danh sách nhân viên và thông tin phân trang.
public sealed class PagedEmployeeResponseDto
{
    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public IReadOnlyList<EmployeeResponseDto> Items { get; set; } = [];

    // Trang đang xem, mặc định là trang 1.
    public int PageNumber { get; set; }

    // Số bản ghi trong một trang.
    public int PageSize { get; set; }

    // Tổng số bản ghi phù hợp bộ lọc.
    public int TotalItems { get; set; }

    // Tổng số trang.
    public int TotalPages { get; set; }

    // Tổng số nhân viên.
    public int TotalEmployees { get; set; }

    // Số bản ghi đang hoạt động.
    public int ActiveCount { get; set; }

    // Số bản ghi đã ngừng hoạt động.
    public int InactiveCount { get; set; }

    // Số phòng ban khác nhau.
    public int DepartmentCount { get; set; }

    // Có trang trước khi trang hiện tại lớn hơn 1.
    public bool HasPreviousPage => PageNumber > 1;

    // Có trang sau khi chưa tới trang cuối.
    public bool HasNextPage => PageNumber < TotalPages;
}
