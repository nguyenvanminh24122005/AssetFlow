// Ghi chú: using nhập namespace AssetFlow.Api.Data để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Data;
// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Handovers để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Handovers;
// Ghi chú: using nhập namespace AssetFlow.Api.Entities để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Entities;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Implementations.
namespace AssetFlow.Api.Services.Implementations;

// Ghi chú: Service xử lý nghiệp vụ bàn giao và trả tài sản.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetHandoverService : IAssetHandoverService
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _dbContext chỉ được gán khi khởi tạo.
    // Ghi chú: _dbContext giữ đối tượng AssetFlowDbContext để lớp sử dụng.
    private readonly AssetFlowDbContext _dbContext;

    // Ghi chú: Constructor nhận DbContext để Service đọc và ghi dữ liệu SQL Server.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetHandoverService(AssetFlowDbContext dbContext)
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _dbContext = dbContext;
    }

    // Ghi chú: Tạo truy vấn, áp dụng bộ lọc rồi lấy toàn bộ kết quả phù hợp.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<IReadOnlyList<AssetHandoverResponseDto>> GetAllAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: ID nhân viên dùng để lọc hoặc chọn người nhận.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        int? employeeId,
        // Ghi chú: Trạng thái dùng để lọc dữ liệu; có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        HandoverStatus? status
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.AssetHandovers
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(handover => handover.Employee)
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(handover => handover.Items)
                // Ghi chú: Lấy sâu thêm một cấp dữ liệu liên quan.
                .ThenInclude(item => item.Asset)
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
            query = query.Where(handover =>
                // Ghi chú: || chỉ cần một trong các điều kiện đúng.
                handover.HandoverCode.Contains(normalizedKeyword) ||
                handover.Employee.EmployeeCode.Contains(normalizedKeyword) ||
                handover.Employee.FullName.Contains(normalizedKeyword)
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (employeeId.HasValue)
        {
            query = query.Where(handover =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                handover.EmployeeId == employeeId.Value
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (status.HasValue)
        {
            query = query.Where(handover =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                handover.Status == status.Value
            );
        }

        // Ghi chú: Danh sách phiếu bàn giao được lấy từ database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handovers = await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(handover => handover.CreatedAt)
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return handovers
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(MapToResponse)
            // Ghi chú: Chuyển kết quả đang có thành List.
            .ToList();
    }


    // Ghi chú: Lọc dữ liệu, tính phân trang và lấy dữ liệu của trang hiện tại.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<PagedAssetHandoverResponseDto> GetPagedAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: ID nhân viên dùng để lọc hoặc chọn người nhận.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        int? employeeId,
        // Ghi chú: Trạng thái dùng để lọc dữ liệu; có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        HandoverStatus? status,
        // Ghi chú: Số trang cần lấy.
        int pageNumber,
        // Ghi chú: Số bản ghi muốn hiển thị trên một trang.
        int pageSize
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.AssetHandovers
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(handover => handover.Employee)
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(handover => handover.Items)
                // Ghi chú: Lấy sâu thêm một cấp dữ liệu liên quan.
                .ThenInclude(item => item.Asset)
            // Ghi chú: Giữ truy vấn ở dạng có thể nối thêm Where, Skip và Take.
            .AsQueryable();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Ghi chú: Từ khóa sau khi bỏ khoảng trắng ở đầu và cuối.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(handover =>
                handover.HandoverCode.Contains(normalizedKeyword) ||
                handover.Employee.EmployeeCode.Contains(normalizedKeyword) ||
                handover.Employee.FullName.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    handover.Employee.Department != null &&
                    handover.Employee.Department.Contains(
                        normalizedKeyword
                    )
                )
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (employeeId.HasValue)
        {
            query = query.Where(handover =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                handover.EmployeeId == employeeId.Value
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (status.HasValue)
        {
            query = query.Where(handover =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                handover.Status == status.Value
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
        if (totalItems == 0)
        {
            pageNumber = 1;
        }
        // Ghi chú: else if kiểm tra điều kiện tiếp theo khi điều kiện trước sai.
        else if (pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        // Ghi chú: Danh sách phiếu bàn giao được lấy từ database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handovers = await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(handover =>
                handover.CreatedAt
            )
            // Ghi chú: Bỏ qua dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Ghi chú: Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();

        // Ghi chú: Tổng số phiếu bàn giao trong database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var totalHandovers =
            await _dbContext.AssetHandovers
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync();

        // Ghi chú: Số phiếu đang ở trạng thái Draft.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var draftCount =
            await _dbContext.AssetHandovers
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync(handover =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    handover.Status ==
                    HandoverStatus.Draft
                );

        // Ghi chú: Số bản ghi đang hoạt động hoặc phiếu chưa hoàn tất việc trả.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var activeCount =
            await _dbContext.AssetHandovers
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync(handover =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    handover.Status ==
                        HandoverStatus.Completed ||
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    handover.Status ==
                        HandoverStatus.PartiallyReturned
                );

        // Ghi chú: Số phiếu đã trả hết tài sản.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var returnedCount =
            await _dbContext.AssetHandovers
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync(handover =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    handover.Status ==
                    HandoverStatus.Returned
                );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new PagedAssetHandoverResponseDto
        {
            // Ghi chú: Gán trường Items cho đối tượng kết quả.
            Items = handovers
                // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
                .Select(MapToResponse)
                // Ghi chú: Chuyển kết quả đang có thành List.
                .ToList(),
            // Ghi chú: Gán trường PageNumber cho đối tượng kết quả.
            PageNumber = pageNumber,
            // Ghi chú: Gán trường PageSize cho đối tượng kết quả.
            PageSize = pageSize,
            // Ghi chú: Gán trường TotalItems cho đối tượng kết quả.
            TotalItems = totalItems,
            // Ghi chú: Gán trường TotalPages cho đối tượng kết quả.
            TotalPages = totalPages,
            // Ghi chú: Gán trường TotalHandovers cho đối tượng kết quả.
            TotalHandovers = totalHandovers,
            // Ghi chú: Gán trường DraftCount cho đối tượng kết quả.
            DraftCount = draftCount,
            // Ghi chú: Gán trường ActiveCount cho đối tượng kết quả.
            ActiveCount = activeCount,
            // Ghi chú: Gán trường ReturnedCount cho đối tượng kết quả.
            ReturnedCount = returnedCount
        };
    }

    // Ghi chú: Tìm một bản ghi theo ID và chuyển sang Response DTO.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetHandoverResponseDto?> GetByIdAsync(int id)
    {
        // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handover = await GetHandoverEntityAsync(id);

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return handover is null
            ? null
            : MapToResponse(handover);
    }

    // Ghi chú: Kiểm tra nghiệp vụ, tạo Entity mới và lưu xuống database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetHandoverResponseDto> CreateAsync(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        CreateAssetHandoverDto request
    )
    {
        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (request.Items.Count == 0)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Phiếu bàn giao phải có ít nhất một tài sản."
            );
        }

        // Ghi chú: Mã sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedCode = request.HandoverCode
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Kết quả kiểm tra mã đã tồn tại trong database hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var codeExists = await _dbContext.AssetHandovers
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(handover =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                handover.HandoverCode == normalizedCode
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (codeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã phiếu bàn giao đã tồn tại."
            );
        }

        // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var employee = await _dbContext.Employees
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == request.EmployeeId
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (employee is null)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Nhân viên nhận tài sản không tồn tại."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!employee.IsActive)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Không thể bàn giao tài sản cho nhân viên đã ngừng hoạt động."
            );
        }

        // Ghi chú: Danh sách ID tài sản mà người dùng chọn trong phiếu.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var assetIds = request.Items
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(item => item.AssetId)
            // Ghi chú: Chuyển kết quả đang có thành List.
            .ToList();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (assetIds.Count != assetIds.Distinct().Count())
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Một tài sản không được xuất hiện nhiều lần trong cùng phiếu."
            );
        }

        // Ghi chú: Danh sách tài sản được lấy từ database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var assets = await _dbContext.Assets
            // Ghi chú: Lọc các bản ghi thỏa điều kiện.
            .Where(asset => assetIds.Contains(asset.Id))
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (assets.Count != assetIds.Count)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Có tài sản được chọn không tồn tại."
            );
        }

        // Ghi chú: Danh sách mã tài sản không ở trạng thái Available.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var unavailableAssets = assets
            // Ghi chú: Lọc các bản ghi thỏa điều kiện.
            .Where(asset => asset.Status != AssetStatus.Available)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(asset => asset.AssetCode)
            // Ghi chú: Chuyển kết quả đang có thành List.
            .ToList();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (unavailableAssets.Count > 0)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Các tài sản sau không ở trạng thái sẵn sàng: " +
                string.Join(", ", unavailableAssets)
            );
        }

        // Ghi chú: Từ điển giúp tìm nhanh DTO chi tiết theo AssetId.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var itemRequests = request.Items
            // Ghi chú: Chuyển dữ liệu thành từ điển để tra cứu nhanh theo khóa.
            .ToDictionary(item => item.AssetId);

        // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: new tạo một đối tượng mới trong bộ nhớ.
        var handover = new AssetHandover
        {
            // Ghi chú: Gán trường HandoverCode cho đối tượng kết quả.
            HandoverCode = normalizedCode,
            // Ghi chú: Gán trường EmployeeId cho đối tượng kết quả.
            EmployeeId = employee.Id,
            // Ghi chú: Gán trường Employee cho đối tượng kết quả.
            Employee = employee,
            // Ghi chú: Gán trường HandoverDate cho đối tượng kết quả.
            HandoverDate = request.HandoverDate,
            // Ghi chú: Gán trường Status cho đối tượng kết quả.
            Status = HandoverStatus.Draft,
            // Ghi chú: Gán trường Note cho đối tượng kết quả.
            Note = NormalizeOptionalValue(request.Note),
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = DateTime.UtcNow
        };

        // Ghi chú: foreach lần lượt xử lý từng phần tử trong danh sách.
        foreach (var asset in assets)
        {
            // Ghi chú: DTO chứa tình trạng và ghi chú của một tài sản khi giao.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var itemRequest = itemRequests[asset.Id];

            handover.Items.Add(new AssetHandoverItem
            {
                // Ghi chú: Gán trường AssetId cho đối tượng kết quả.
                AssetId = asset.Id,
                Asset = asset,
                ConditionAtHandover =
                    itemRequest.ConditionAtHandover,
                HandoverNote =
                    NormalizeOptionalValue(
                        itemRequest.HandoverNote
                    )
            });

            // Giữ chỗ thiết bị trong lúc phiếu đang Draft.
            // Ghi chú: Gán giá trị mới cho asset.Status.
            asset.Status = AssetStatus.PendingHandover;
            // Ghi chú: Gán giá trị mới cho asset.UpdatedAt.
            // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
            asset.UpdatedAt = DateTime.UtcNow;
        }

        // Ghi chú: Đánh dấu Entity mới để EF Core thêm vào database khi SaveChanges.
        _dbContext.AssetHandovers.Add(handover);
        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(handover);
    }

    // Ghi chú: Kiểm tra phiếu nháp rồi xác nhận việc bàn giao thực tế.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetHandoverResponseDto?> ConfirmAsync(int id)
    {
        // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handover = await GetHandoverEntityAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (handover is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (handover.Status != HandoverStatus.Draft)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Chỉ có thể xác nhận phiếu đang ở trạng thái Draft."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (handover.Items.Count == 0)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Phiếu bàn giao không có tài sản."
            );
        }

        // Ghi chú: foreach lần lượt xử lý từng phần tử trong danh sách.
        foreach (var item in handover.Items)
        {
            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            if (item.Asset.Status != AssetStatus.PendingHandover)
            {
                // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
                throw new InvalidOperationException(
                    $"Tài sản {item.Asset.AssetCode} không còn ở trạng thái chờ bàn giao."
                );
            }

            // Ghi chú: Gán giá trị mới cho item.Asset.Status.
            item.Asset.Status = AssetStatus.InUse;
            // Ghi chú: Gán giá trị mới cho item.Asset.UpdatedAt.
            // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
            item.Asset.UpdatedAt = DateTime.UtcNow;
        }

        // Ghi chú: Gán giá trị mới cho handover.Status.
        handover.Status = HandoverStatus.Completed;
        // Ghi chú: Gán giá trị mới cho handover.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        handover.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(handover);
    }

    // Ghi chú: Ghi nhận việc trả một tài sản và cập nhật trạng thái phiếu.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetHandoverResponseDto?> ReturnAssetAsync(
        // Ghi chú: ID của phiếu bàn giao cần xử lý.
        int handoverId,
        // Ghi chú: ID của dòng tài sản trong phiếu.
        int itemId,
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        ReturnAssetDto request
    )
    {
        // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handover = await GetHandoverEntityAsync(handoverId);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (handover is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (
            // Ghi chú: != kiểm tra hai giá trị khác nhau.
            handover.Status != HandoverStatus.Completed &&
            // Ghi chú: != kiểm tra hai giá trị khác nhau.
            handover.Status != HandoverStatus.PartiallyReturned
        )
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Phiếu hiện tại không cho phép trả tài sản."
            );
        }

        // Ghi chú: Một dòng chi tiết tài sản trong phiếu bàn giao.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var item = handover.Items
            // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
            .FirstOrDefault(item => item.Id == itemId);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (item is null)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Không tìm thấy tài sản trong phiếu bàn giao."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (item.ReturnedAt.HasValue)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Tài sản này đã được trả trước đó."
            );
        }

        // Ghi chú: Gán giá trị mới cho item.ReturnedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        item.ReturnedAt = DateTime.UtcNow;
        // Ghi chú: Gán giá trị mới cho item.ConditionAtReturn.
        item.ConditionAtReturn = request.ConditionAtReturn;
        // Ghi chú: Gán giá trị mới cho item.ReturnNote.
        item.ReturnNote =
            NormalizeOptionalValue(request.ReturnNote);

        // Ghi chú: Gán giá trị mới cho item.Asset.Status.
        item.Asset.Status =
            // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
            request.ConditionAtReturn == AssetCondition.Damaged
                ? AssetStatus.Damaged
                : AssetStatus.Available;

        // Ghi chú: Gán giá trị mới cho item.Asset.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        item.Asset.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Kết quả kiểm tra tất cả tài sản trong phiếu đã được trả chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var allReturned = handover.Items
            // Ghi chú: Kiểm tra tất cả phần tử đều thỏa điều kiện.
            .All(handoverItem =>
                handoverItem.ReturnedAt.HasValue
            );

        // Ghi chú: Gán giá trị mới cho handover.Status.
        handover.Status = allReturned
            ? HandoverStatus.Returned
            : HandoverStatus.PartiallyReturned;

        // Ghi chú: Gán giá trị mới cho handover.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        handover.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(handover);
    }

    // Ghi chú: Hủy phiếu nháp và đưa tài sản về trạng thái khả dụng.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetHandoverResponseDto?> CancelAsync(int id)
    {
        // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handover = await GetHandoverEntityAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (handover is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (handover.Status != HandoverStatus.Draft)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Chỉ có thể hủy phiếu đang ở trạng thái Draft."
            );
        }

        // Ghi chú: foreach lần lượt xử lý từng phần tử trong danh sách.
        foreach (var item in handover.Items)
        {
            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            if (item.Asset.Status == AssetStatus.PendingHandover)
            {
                // Ghi chú: Gán giá trị mới cho item.Asset.Status.
                item.Asset.Status = AssetStatus.Available;
                // Ghi chú: Gán giá trị mới cho item.Asset.UpdatedAt.
                // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
                item.Asset.UpdatedAt = DateTime.UtcNow;
            }
        }

        // Ghi chú: Gán giá trị mới cho handover.Status.
        handover.Status = HandoverStatus.Cancelled;
        // Ghi chú: Gán giá trị mới cho handover.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        handover.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(handover);
    }

    // Ghi chú: Lấy đầy đủ phiếu, nhân viên và các tài sản liên quan.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    private async Task<AssetHandover?> GetHandoverEntityAsync(
        // Ghi chú: ID của bản ghi cần tìm hoặc xử lý.
        int id
    )
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await _dbContext.AssetHandovers
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(handover => handover.Employee)
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(handover => handover.Items)
                // Ghi chú: Lấy sâu thêm một cấp dữ liệu liên quan.
                .ThenInclude(item => item.Asset)
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(handover =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                handover.Id == id
            );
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
    private static AssetHandoverResponseDto MapToResponse(
        // Ghi chú: Entity phiếu bàn giao cần chuyển hoặc xử lý.
        AssetHandover handover
    )
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new AssetHandoverResponseDto
        {
            // Ghi chú: Gán trường Id cho đối tượng kết quả.
            Id = handover.Id,
            // Ghi chú: Gán trường HandoverCode cho đối tượng kết quả.
            HandoverCode = handover.HandoverCode,
            // Ghi chú: Gán trường EmployeeId cho đối tượng kết quả.
            EmployeeId = handover.EmployeeId,
            // Ghi chú: Gán trường EmployeeCode cho đối tượng kết quả.
            EmployeeCode = handover.Employee.EmployeeCode,
            // Ghi chú: Gán trường EmployeeName cho đối tượng kết quả.
            EmployeeName = handover.Employee.FullName,
            // Ghi chú: Gán trường Department cho đối tượng kết quả.
            Department = handover.Employee.Department,
            // Ghi chú: Gán trường HandoverDate cho đối tượng kết quả.
            HandoverDate = handover.HandoverDate,
            // Ghi chú: Gán trường StatusValue cho đối tượng kết quả.
            StatusValue = (int)handover.Status,
            // Ghi chú: Gán trường Status cho đối tượng kết quả.
            Status = handover.Status.ToString(),
            // Ghi chú: Gán trường Note cho đối tượng kết quả.
            Note = handover.Note,
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = handover.CreatedAt,
            // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
            UpdatedAt = handover.UpdatedAt,
            // Ghi chú: Gán trường TotalAssets cho đối tượng kết quả.
            TotalAssets = handover.Items.Count,
            // Ghi chú: Gán trường ReturnedAssets cho đối tượng kết quả.
            ReturnedAssets = handover.Items.Count(item =>
                item.ReturnedAt.HasValue
            ),
            // Ghi chú: Gán trường Items cho đối tượng kết quả.
            Items = handover.Items
                // Ghi chú: Sắp xếp tăng dần.
                .OrderBy(item => item.Id)
                // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
                .Select(item =>
                    new AssetHandoverItemResponseDto
                    {
                        // Ghi chú: Gán trường Id cho đối tượng kết quả.
                        Id = item.Id,
                        // Ghi chú: Gán trường AssetId cho đối tượng kết quả.
                        AssetId = item.AssetId,
                        // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
                        AssetCode = item.Asset.AssetCode,
                        // Ghi chú: Gán trường AssetName cho đối tượng kết quả.
                        AssetName = item.Asset.Name,
                        // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
                        SerialNumber = item.Asset.SerialNumber,
                        ConditionAtHandoverValue =
                            (int)item.ConditionAtHandover,
                        ConditionAtHandover =
                            item.ConditionAtHandover.ToString(),
                        // Ghi chú: Gán trường HandoverNote cho đối tượng kết quả.
                        HandoverNote = item.HandoverNote,
                        // Ghi chú: Gán trường ReturnedAt cho đối tượng kết quả.
                        ReturnedAt = item.ReturnedAt,
                        ConditionAtReturnValue =
                            item.ConditionAtReturn.HasValue
                                ? (int)item.ConditionAtReturn.Value
                                : null,
                        ConditionAtReturn =
                            // Ghi chú: ?. chỉ truy cập tiếp khi đối tượng bên trái không phải null.
                            item.ConditionAtReturn?.ToString(),
                        // Ghi chú: Gán trường ReturnNote cho đối tượng kết quả.
                        ReturnNote = item.ReturnNote,
                        // Ghi chú: Gán trường IsReturned cho đối tượng kết quả.
                        IsReturned = item.ReturnedAt.HasValue
                    }
                )
                // Ghi chú: Chuyển kết quả đang có thành List.
                .ToList()
        };
    }
}
