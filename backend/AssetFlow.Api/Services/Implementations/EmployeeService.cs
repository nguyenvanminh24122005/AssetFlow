using AssetFlow.Api.Data;
using AssetFlow.Api.DTOs.Employees;
using AssetFlow.Api.Entities;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetFlow.Api.Services.Implementations;

// Xử lý nghiệp vụ nhân viên và truy cập database qua DbContext.
public class EmployeeService : IEmployeeService
{
    // Dùng để đọc và lưu dữ liệu trong SQL Server.
    private readonly AssetFlowDbContext _dbContext;

    // Nhận DbContext từ Dependency Injection.
    public EmployeeService(AssetFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Lấy, tìm kiếm và lọc danh sách nhân viên.
    public async Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(
        string? keyword,
        string? department,
        bool? isActive
    )
    {
        // Tạo truy vấn từ bảng, chưa lấy dữ liệu ngay.
        var query = _dbContext.Employees
            .AsNoTracking()
            .AsQueryable();

        // Có từ khóa thì mới thêm điều kiện tìm kiếm.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ khoảng trắng thừa ở đầu và cuối.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(employee =>
                employee.EmployeeCode.Contains(normalizedKeyword) ||
                employee.FullName.Contains(normalizedKeyword) ||
                (
                    employee.Email != null &&
                    employee.Email.Contains(normalizedKeyword)
                ) ||
                (
                    employee.PhoneNumber != null &&
                    employee.PhoneNumber.Contains(normalizedKeyword)
                )
            );
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            var normalizedDepartment = department.Trim();

            query = query.Where(employee =>
                employee.Department != null &&
                employee.Department.Contains(normalizedDepartment)
            );
        }

        if (isActive.HasValue)
        {
            query = query.Where(employee =>
                employee.IsActive == isActive.Value
            );
        }

        return await query
            .OrderByDescending(employee => employee.CreatedAt)
            .Select(employee => new EmployeeResponseDto
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Position = employee.Position,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            })
            .ToListAsync();
    }

    // Lấy nhân viên theo trang và tính thống kê.
    public async Task<PagedEmployeeResponseDto> GetPagedAsync(
        string? keyword,
        string? department,
        bool? isActive,
        int pageNumber,
        int pageSize
    )
    {
        // Tạo truy vấn từ bảng, chưa lấy dữ liệu ngay.
        var query = _dbContext.Employees
            .AsNoTracking()
            .AsQueryable();

        // Có từ khóa thì mới thêm điều kiện tìm kiếm.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ khoảng trắng thừa ở đầu và cuối.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(employee =>
                employee.EmployeeCode.Contains(normalizedKeyword) ||
                employee.FullName.Contains(normalizedKeyword) ||
                (
                    employee.Email != null &&
                    employee.Email.Contains(normalizedKeyword)
                ) ||
                (
                    employee.PhoneNumber != null &&
                    employee.PhoneNumber.Contains(normalizedKeyword)
                ) ||
                (
                    employee.Department != null &&
                    employee.Department.Contains(normalizedKeyword)
                ) ||
                (
                    employee.Position != null &&
                    employee.Position.Contains(normalizedKeyword)
                )
            );
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            var normalizedDepartment = department.Trim();

            query = query.Where(employee =>
                employee.Department != null &&
                employee.Department.Contains(normalizedDepartment)
            );
        }

        if (isActive.HasValue)
        {
            query = query.Where(employee =>
                employee.IsActive == isActive.Value
            );
        }

        // Đếm kết quả sau khi tìm kiếm và lọc.
        var totalItems = await query.CountAsync();

        // Tính tổng trang và làm tròn lên.
        var totalPages = totalItems == 0
            ? 0
            : (int)Math.Ceiling(
                totalItems / (double)pageSize
            );

        if (totalPages > 0 && pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        var items = await query
            .OrderByDescending(employee => employee.CreatedAt)
            // Bỏ dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            .Select(employee => new EmployeeResponseDto
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Position = employee.Position,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            })
            .ToListAsync();

        var totalEmployees = await _dbContext.Employees
            .AsNoTracking()
            .CountAsync();

        var activeCount = await _dbContext.Employees
            .AsNoTracking()
            .CountAsync(employee => employee.IsActive);

        var inactiveCount = totalEmployees - activeCount;

        var departmentCount = await _dbContext.Employees
            .AsNoTracking()
            .Where(employee =>
                employee.Department != null &&
                employee.Department != ""
            )
            .Select(employee => employee.Department)
            .Distinct()
            .CountAsync();

        return new PagedEmployeeResponseDto
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            TotalEmployees = totalEmployees,
            ActiveCount = activeCount,
            InactiveCount = inactiveCount,
            DepartmentCount = departmentCount
        };
    }

    // Tìm nhân viên theo ID; không có thì trả null.
    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .Where(employee => employee.Id == id)
            .Select(employee => new EmployeeResponseDto
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Position = employee.Position,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    // Chuẩn hóa dữ liệu, kiểm tra trùng rồi thêm nhân viên.
    public async Task<EmployeeResponseDto> CreateAsync(
        CreateEmployeeDto request
    )
    {
        var normalizedCode = request.EmployeeCode
            .Trim()
            .ToUpperInvariant();

        // Chuẩn hóa email để kiểm tra trùng chính xác.
        var normalizedEmail = NormalizeEmail(request.Email);

        var codeExists = await _dbContext.Employees
            .AnyAsync(employee =>
                employee.EmployeeCode == normalizedCode
            );

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Mã nhân viên đã tồn tại."
            );
        }

        if (normalizedEmail is not null)
        {
            var emailExists = await _dbContext.Employees
                .AnyAsync(employee =>
                    employee.Email == normalizedEmail
                );

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email nhân viên đã tồn tại."
                );
            }
        }

        var employee = new Employee
        {
            EmployeeCode = normalizedCode,
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber =
                NormalizeOptionalValue(request.PhoneNumber),
            Department =
                NormalizeOptionalValue(request.Department),
            Position =
                NormalizeOptionalValue(request.Position),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Đánh dấu nhân viên mới cần được INSERT.
        _dbContext.Employees.Add(employee);
        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return MapToResponse(employee);
    }

    // Tìm, kiểm tra mã và email rồi cập nhật nhân viên.
    public async Task<EmployeeResponseDto?> UpdateAsync(
        int id,
        UpdateEmployeeDto request
    )
    {
        var employee = await _dbContext.Employees
            .FirstOrDefaultAsync(item => item.Id == id);

        if (employee is null)
        {
            return null;
        }

        var normalizedCode = request.EmployeeCode
            .Trim()
            .ToUpperInvariant();

        var normalizedEmail = NormalizeEmail(request.Email);

        var codeExists = await _dbContext.Employees
            .AnyAsync(item =>
                item.EmployeeCode == normalizedCode &&
                item.Id != id
            );

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Mã nhân viên đã được sử dụng bởi nhân viên khác."
            );
        }

        if (normalizedEmail is not null)
        {
            var emailExists = await _dbContext.Employees
                .AnyAsync(item =>
                    item.Email == normalizedEmail &&
                    item.Id != id
                );

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email đã được sử dụng bởi nhân viên khác."
                );
            }
        }

        employee.EmployeeCode = normalizedCode;
        employee.FullName = request.FullName.Trim();
        employee.Email = normalizedEmail;
        employee.PhoneNumber =
            NormalizeOptionalValue(request.PhoneNumber);
        employee.Department =
            NormalizeOptionalValue(request.Department);
        employee.Position =
            NormalizeOptionalValue(request.Position);
        employee.IsActive = request.IsActive;
        employee.UpdatedAt = DateTime.UtcNow;

        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return MapToResponse(employee);
    }

    // Ngừng hoạt động nhân viên, không xóa bản ghi.
    public async Task<bool> DeactivateAsync(int id)
    {
        var employee = await _dbContext.Employees
            .FirstOrDefaultAsync(item => item.Id == id);

        if (employee is null)
        {
            return false;
        }

        // Xóa mềm: chỉ ngừng hoạt động nhân viên.
        employee.IsActive = false;
        employee.UpdatedAt = DateTime.UtcNow;

        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return true;
    }

    // Làm sạch email và chuyển về chữ thường.
    private static string? NormalizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        return email.Trim().ToLowerInvariant();
    }

    // Làm sạch chuỗi không bắt buộc.
    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // Chuyển Entity nhân viên thành Response DTO.
    private static EmployeeResponseDto MapToResponse(
        Employee employee
    )
    {
        return new EmployeeResponseDto
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FullName = employee.FullName,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            Department = employee.Department,
            Position = employee.Position,
            IsActive = employee.IsActive,
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt
        };
    }
}