// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Employees để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Employees;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Interfaces.
namespace AssetFlow.Api.Services.Interfaces;

// Ghi chú: Interface quy định các hàm Service nhân viên phải có.
// Ghi chú: Interface chỉ khai báo hàm, không viết phần xử lý bên trong.
public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(
        string? keyword,
        string? department,
        bool? isActive
    );

    Task<PagedEmployeeResponseDto> GetPagedAsync(
        string? keyword,
        string? department,
        bool? isActive,
        int pageNumber,
        int pageSize
    );

    Task<EmployeeResponseDto?> GetByIdAsync(int id);

    Task<EmployeeResponseDto> CreateAsync(
        CreateEmployeeDto request
    );

    Task<EmployeeResponseDto?> UpdateAsync(
        int id,
        UpdateEmployeeDto request
    );

    Task<bool> DeactivateAsync(int id);
}
