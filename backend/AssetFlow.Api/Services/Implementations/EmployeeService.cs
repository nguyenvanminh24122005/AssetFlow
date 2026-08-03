// Ghi chú: using nhập namespace AssetFlow.Api.Data để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Data;
// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Employees để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Employees;
// Ghi chú: using nhập namespace AssetFlow.Api.Entities để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Entities;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Implementations.
namespace AssetFlow.Api.Services.Implementations;

// Ghi chú: Service xử lý nghiệp vụ nhân viên.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class EmployeeService : IEmployeeService
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _dbContext chỉ được gán khi khởi tạo.
    // Ghi chú: _dbContext giữ đối tượng AssetFlowDbContext để lớp sử dụng.
    private readonly AssetFlowDbContext _dbContext;

    // Ghi chú: Constructor nhận DbContext để Service đọc và ghi dữ liệu SQL Server.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public EmployeeService(AssetFlowDbContext dbContext)
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _dbContext = dbContext;
    }

    // Ghi chú: Tạo truy vấn, áp dụng bộ lọc rồi lấy toàn bộ kết quả phù hợp.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: Tham số department cung cấp dữ liệu đầu vào cho hàm.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? department,
        // Ghi chú: Bộ lọc trạng thái hoạt động; null nghĩa là không lọc.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        bool? isActive
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.Employees
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Giữ truy vấn ở dạng có thể nối thêm Where, Skip và Take.
            .AsQueryable();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Ghi chú: Từ khóa sau khi bỏ khoảng trắng ở đầu và cuối.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var normalizedKeyword = keyword.Trim();

            // Ghi chú: => tạo biểu thức lambda; tên bên trái đại diện cho từng phần tử đang xét.
            query = query.Where(employee =>
                // Ghi chú: || chỉ cần một trong các điều kiện đúng.
                employee.EmployeeCode.Contains(normalizedKeyword) ||
                employee.FullName.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    employee.Email != null &&
                    employee.Email.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    employee.PhoneNumber != null &&
                    employee.PhoneNumber.Contains(normalizedKeyword)
                )
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!string.IsNullOrWhiteSpace(department))
        {
            // Ghi chú: Tên phòng ban sau khi bỏ khoảng trắng thừa.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var normalizedDepartment = department.Trim();

            query = query.Where(employee =>
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                employee.Department != null &&
                employee.Department.Contains(normalizedDepartment)
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (isActive.HasValue)
        {
            query = query.Where(employee =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                employee.IsActive == isActive.Value
            );
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(employee => employee.CreatedAt)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(employee => new EmployeeResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = employee.Id,
                // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
                EmployeeCode = employee.EmployeeCode,
                // Ghi chú: Gán trường FullName cho đối tượng kết quả.
                FullName = employee.FullName,
                // Ghi chú: Gán trường Email cho đối tượng kết quả.
                Email = employee.Email,
                // Ghi chú: Gán trường PhoneNumber cho đối tượng kết quả.
                PhoneNumber = employee.PhoneNumber,
                // Ghi chú: Gán trường Department cho đối tượng kết quả.
                Department = employee.Department,
                // Ghi chú: Gán trường Position cho đối tượng kết quả.
                Position = employee.Position,
                // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                IsActive = employee.IsActive,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = employee.CreatedAt,
                // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                UpdatedAt = employee.UpdatedAt
            })
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();
    }

    // Ghi chú: Lọc dữ liệu, tính phân trang và lấy dữ liệu của trang hiện tại.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<PagedEmployeeResponseDto> GetPagedAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: Tham số department cung cấp dữ liệu đầu vào cho hàm.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? department,
        // Ghi chú: Bộ lọc trạng thái hoạt động; null nghĩa là không lọc.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        bool? isActive,
        // Ghi chú: Số trang cần lấy.
        int pageNumber,
        // Ghi chú: Số bản ghi muốn hiển thị trên một trang.
        int pageSize
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.Employees
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Giữ truy vấn ở dạng có thể nối thêm Where, Skip và Take.
            .AsQueryable();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Ghi chú: Từ khóa sau khi bỏ khoảng trắng ở đầu và cuối.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(employee =>
                employee.EmployeeCode.Contains(normalizedKeyword) ||
                employee.FullName.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    employee.Email != null &&
                    employee.Email.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    employee.PhoneNumber != null &&
                    employee.PhoneNumber.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    employee.Department != null &&
                    employee.Department.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    employee.Position != null &&
                    employee.Position.Contains(normalizedKeyword)
                )
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!string.IsNullOrWhiteSpace(department))
        {
            // Ghi chú: Tên phòng ban sau khi bỏ khoảng trắng thừa.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var normalizedDepartment = department.Trim();

            query = query.Where(employee =>
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                employee.Department != null &&
                employee.Department.Contains(normalizedDepartment)
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (isActive.HasValue)
        {
            query = query.Where(employee =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                employee.IsActive == isActive.Value
            );
        }

        // Ghi chú: Tổng số bản ghi phù hợp với điều kiện tìm kiếm và lọc.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var totalItems = await query.CountAsync();

        // Ghi chú: Tổng số trang sau khi chia TotalItems cho PageSize.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var totalPages = totalItems == 0
            ? 0
            : (int)Math.Ceiling(
                totalItems / (double)pageSize
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (totalPages > 0 && pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        // Ghi chú: Danh sách bản ghi thuộc trang hiện tại.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var items = await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(employee => employee.CreatedAt)
            // Ghi chú: Bỏ qua dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Ghi chú: Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(employee => new EmployeeResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = employee.Id,
                // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
                EmployeeCode = employee.EmployeeCode,
                // Ghi chú: Gán trường FullName cho đối tượng kết quả.
                FullName = employee.FullName,
                // Ghi chú: Gán trường Email cho đối tượng kết quả.
                Email = employee.Email,
                // Ghi chú: Gán trường PhoneNumber cho đối tượng kết quả.
                PhoneNumber = employee.PhoneNumber,
                // Ghi chú: Gán trường Department cho đối tượng kết quả.
                Department = employee.Department,
                // Ghi chú: Gán trường Position cho đối tượng kết quả.
                Position = employee.Position,
                // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                IsActive = employee.IsActive,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = employee.CreatedAt,
                // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                UpdatedAt = employee.UpdatedAt
            })
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();

        // Ghi chú: Tổng số nhân viên trong database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var totalEmployees = await _dbContext.Employees
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
            .CountAsync();

        // Ghi chú: Số bản ghi đang hoạt động hoặc phiếu chưa hoàn tất việc trả.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var activeCount = await _dbContext.Employees
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
            .CountAsync(employee => employee.IsActive);

        // Ghi chú: Số nhân viên hoặc danh mục đã ngừng hoạt động.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var inactiveCount = totalEmployees - activeCount;

        // Ghi chú: Số phòng ban khác nhau.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var departmentCount = await _dbContext.Employees
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lọc các bản ghi thỏa điều kiện.
            .Where(employee =>
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                employee.Department != null &&
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                employee.Department != ""
            )
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(employee => employee.Department)
            // Ghi chú: Loại bỏ các giá trị bị trùng.
            .Distinct()
            // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
            .CountAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new PagedEmployeeResponseDto
        {
            // Ghi chú: Gán trường Items cho đối tượng kết quả.
            Items = items,
            // Ghi chú: Gán trường PageNumber cho đối tượng kết quả.
            PageNumber = pageNumber,
            // Ghi chú: Gán trường PageSize cho đối tượng kết quả.
            PageSize = pageSize,
            // Ghi chú: Gán trường TotalItems cho đối tượng kết quả.
            TotalItems = totalItems,
            // Ghi chú: Gán trường TotalPages cho đối tượng kết quả.
            TotalPages = totalPages,
            // Ghi chú: Gán trường TotalEmployees cho đối tượng kết quả.
            TotalEmployees = totalEmployees,
            // Ghi chú: Gán trường ActiveCount cho đối tượng kết quả.
            ActiveCount = activeCount,
            // Ghi chú: Gán trường InactiveCount cho đối tượng kết quả.
            InactiveCount = inactiveCount,
            // Ghi chú: Gán trường DepartmentCount cho đối tượng kết quả.
            DepartmentCount = departmentCount
        };
    }

    // Ghi chú: Tìm một bản ghi theo ID và chuyển sang Response DTO.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await _dbContext.Employees
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lọc các bản ghi thỏa điều kiện.
            .Where(employee => employee.Id == id)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(employee => new EmployeeResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = employee.Id,
                // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
                EmployeeCode = employee.EmployeeCode,
                // Ghi chú: Gán trường FullName cho đối tượng kết quả.
                FullName = employee.FullName,
                // Ghi chú: Gán trường Email cho đối tượng kết quả.
                Email = employee.Email,
                // Ghi chú: Gán trường PhoneNumber cho đối tượng kết quả.
                PhoneNumber = employee.PhoneNumber,
                // Ghi chú: Gán trường Department cho đối tượng kết quả.
                Department = employee.Department,
                // Ghi chú: Gán trường Position cho đối tượng kết quả.
                Position = employee.Position,
                // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                IsActive = employee.IsActive,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = employee.CreatedAt,
                // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                UpdatedAt = employee.UpdatedAt
            })
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync();
    }

    // Ghi chú: Kiểm tra nghiệp vụ, tạo Entity mới và lưu xuống database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<EmployeeResponseDto> CreateAsync(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        CreateEmployeeDto request
    )
    {
        // Ghi chú: Mã sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedCode = request.EmployeeCode
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Email sau khi được làm sạch và chuyển thành chữ thường.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedEmail = NormalizeEmail(request.Email);

        // Ghi chú: Kết quả kiểm tra mã đã tồn tại trong database hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var codeExists = await _dbContext.Employees
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(employee =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                employee.EmployeeCode == normalizedCode
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (codeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã nhân viên đã tồn tại."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (normalizedEmail is not null)
        {
            // Ghi chú: Kết quả kiểm tra email đã bị trùng hay chưa.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var emailExists = await _dbContext.Employees
                // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
                .AnyAsync(employee =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    employee.Email == normalizedEmail
                );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            if (emailExists)
            {
                // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
                throw new InvalidOperationException(
                    "Email nhân viên đã tồn tại."
                );
            }
        }

        // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: new tạo một đối tượng mới trong bộ nhớ.
        var employee = new Employee
        {
            // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
            EmployeeCode = normalizedCode,
            // Ghi chú: Gán trường FullName cho đối tượng kết quả.
            FullName = request.FullName.Trim(),
            // Ghi chú: Gán trường Email cho đối tượng kết quả.
            Email = normalizedEmail,
            PhoneNumber =
                NormalizeOptionalValue(request.PhoneNumber),
            Department =
                NormalizeOptionalValue(request.Department),
            Position =
                NormalizeOptionalValue(request.Position),
            // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
            IsActive = true,
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = DateTime.UtcNow
        };

        // Ghi chú: Đánh dấu Entity mới để EF Core thêm vào database khi SaveChanges.
        _dbContext.Employees.Add(employee);
        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(employee);
    }

    // Ghi chú: Tìm bản ghi, kiểm tra nghiệp vụ rồi cập nhật database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<EmployeeResponseDto?> UpdateAsync(
        // Ghi chú: ID của bản ghi cần tìm hoặc xử lý.
        int id,
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        UpdateEmployeeDto request
    )
    {
        // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var employee = await _dbContext.Employees
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item => item.Id == id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (employee is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: Mã sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedCode = request.EmployeeCode
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Email sau khi được làm sạch và chuyển thành chữ thường.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedEmail = NormalizeEmail(request.Email);

        // Ghi chú: Kết quả kiểm tra mã đã tồn tại trong database hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var codeExists = await _dbContext.Employees
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.EmployeeCode == normalizedCode &&
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                item.Id != id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (codeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã nhân viên đã được sử dụng bởi nhân viên khác."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (normalizedEmail is not null)
        {
            // Ghi chú: Kết quả kiểm tra email đã bị trùng hay chưa.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var emailExists = await _dbContext.Employees
                // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
                .AnyAsync(item =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    item.Email == normalizedEmail &&
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    item.Id != id
                );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            if (emailExists)
            {
                // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
                throw new InvalidOperationException(
                    "Email đã được sử dụng bởi nhân viên khác."
                );
            }
        }

        // Ghi chú: Gán giá trị mới cho employee.EmployeeCode.
        employee.EmployeeCode = normalizedCode;
        // Ghi chú: Gán giá trị mới cho employee.FullName.
        employee.FullName = request.FullName.Trim();
        // Ghi chú: Gán giá trị mới cho employee.Email.
        employee.Email = normalizedEmail;
        // Ghi chú: Gán giá trị mới cho employee.PhoneNumber.
        employee.PhoneNumber =
            NormalizeOptionalValue(request.PhoneNumber);
        // Ghi chú: Gán giá trị mới cho employee.Department.
        employee.Department =
            NormalizeOptionalValue(request.Department);
        // Ghi chú: Gán giá trị mới cho employee.Position.
        employee.Position =
            NormalizeOptionalValue(request.Position);
        // Ghi chú: Gán giá trị mới cho employee.IsActive.
        employee.IsActive = request.IsActive;
        // Ghi chú: Gán giá trị mới cho employee.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        employee.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(employee);
    }

    // Ghi chú: Tìm bản ghi và đổi trạng thái hoạt động thành false.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<bool> DeactivateAsync(int id)
    {
        // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var employee = await _dbContext.Employees
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item => item.Id == id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (employee is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return false;
        }

        // Ghi chú: Gán giá trị mới cho employee.IsActive.
        employee.IsActive = false;
        // Ghi chú: Gán giá trị mới cho employee.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        employee.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return true;
    }

    // Ghi chú: Làm sạch email và chuyển về chữ thường để so sánh thống nhất.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static string? NormalizeEmail(string? email)
    {
        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (string.IsNullOrWhiteSpace(email))
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return email.Trim().ToLowerInvariant();
    }

    // Ghi chú: Làm sạch chuỗi tùy chọn: rỗng thành null, có dữ liệu thì Trim.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static string? NormalizeOptionalValue(string? value)
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // Ghi chú: Chuyển Entity thành Response DTO để trả cho Frontend.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static EmployeeResponseDto MapToResponse(
        // Ghi chú: Entity nhân viên cần chuyển sang DTO.
        Employee employee
    )
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new EmployeeResponseDto
        {
            // Ghi chú: Gán trường Id cho đối tượng kết quả.
            Id = employee.Id,
            // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
            EmployeeCode = employee.EmployeeCode,
            // Ghi chú: Gán trường FullName cho đối tượng kết quả.
            FullName = employee.FullName,
            // Ghi chú: Gán trường Email cho đối tượng kết quả.
            Email = employee.Email,
            // Ghi chú: Gán trường PhoneNumber cho đối tượng kết quả.
            PhoneNumber = employee.PhoneNumber,
            // Ghi chú: Gán trường Department cho đối tượng kết quả.
            Department = employee.Department,
            // Ghi chú: Gán trường Position cho đối tượng kết quả.
            Position = employee.Position,
            // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
            IsActive = employee.IsActive,
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = employee.CreatedAt,
            // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
            UpdatedAt = employee.UpdatedAt
        };
    }
}
