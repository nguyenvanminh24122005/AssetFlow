using AssetFlow.Api.DTOs.Employees;

namespace AssetFlow.Api.Services.Interfaces;

// Interface khai báo các chức năng Service phải thực hiện.
public interface IEmployeeService
{
    // Lấy danh sách và áp dụng điều kiện tìm kiếm, lọc.
    Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(
        string? keyword,
        string? department,
        bool? isActive
    );

    // Lấy dữ liệu theo từng trang.
    Task<PagedEmployeeResponseDto> GetPagedAsync(
        string? keyword,
        string? department,
        bool? isActive,
        int pageNumber,
        int pageSize
    );

    // Tìm một bản ghi theo ID.
    Task<EmployeeResponseDto?> GetByIdAsync(int id);

    // Kiểm tra và tạo bản ghi mới.
    Task<EmployeeResponseDto> CreateAsync(
        CreateEmployeeDto request
    );

    // Tìm, kiểm tra và cập nhật bản ghi.
    Task<EmployeeResponseDto?> UpdateAsync(
        int id,
        UpdateEmployeeDto request
    );

    // Ngừng hoạt động bản ghi, không xóa khỏi database.
    Task<bool> DeactivateAsync(int id);
}
