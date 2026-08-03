// Ghi chú: using nhập namespace AssetFlow.Api.Data để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Data;
// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Assets để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Assets;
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

// Ghi chú: Service xử lý nghiệp vụ tài sản.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetService : IAssetService
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _dbContext chỉ được gán khi khởi tạo.
    // Ghi chú: _dbContext giữ đối tượng AssetFlowDbContext để lớp sử dụng.
    private readonly AssetFlowDbContext _dbContext;

    // Ghi chú: Constructor nhận DbContext để Service đọc và ghi dữ liệu SQL Server.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetService(AssetFlowDbContext dbContext)
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _dbContext = dbContext;
    }

    // Ghi chú: Tạo truy vấn, áp dụng bộ lọc rồi lấy toàn bộ kết quả phù hợp.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<IReadOnlyList<AssetResponseDto>> GetAllAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: ID danh mục dùng để lọc hoặc liên kết tài sản.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        int? categoryId,
        // Ghi chú: Trạng thái dùng để lọc dữ liệu; có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        AssetStatus? status
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.Assets
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(asset => asset.Category)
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
            query = query.Where(asset =>
                // Ghi chú: || chỉ cần một trong các điều kiện đúng.
                asset.AssetCode.Contains(normalizedKeyword) ||
                asset.Name.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    asset.SerialNumber != null &&
                    asset.SerialNumber.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    asset.Brand != null &&
                    asset.Brand.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    asset.Model != null &&
                    asset.Model.Contains(normalizedKeyword)
                )
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (categoryId.HasValue)
        {
            query = query.Where(asset =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                asset.CategoryId == categoryId.Value
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (status.HasValue)
        {
            query = query.Where(asset =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                asset.Status == status.Value
            );
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(asset => asset.CreatedAt)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(asset => new AssetResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = asset.Id,
                // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
                AssetCode = asset.AssetCode,
                // Ghi chú: Gán trường Name cho đối tượng kết quả.
                Name = asset.Name,
                // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
                SerialNumber = asset.SerialNumber,
                // Ghi chú: Gán trường Brand cho đối tượng kết quả.
                Brand = asset.Brand,
                // Ghi chú: Gán trường Model cho đối tượng kết quả.
                Model = asset.Model,
                // Ghi chú: Gán trường PurchaseDate cho đối tượng kết quả.
                PurchaseDate = asset.PurchaseDate,
                // Ghi chú: Gán trường PurchasePrice cho đối tượng kết quả.
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate =
                    asset.WarrantyExpirationDate,
                // Ghi chú: Gán trường StatusValue cho đối tượng kết quả.
                StatusValue = (int)asset.Status,
                // Ghi chú: Gán trường Status cho đối tượng kết quả.
                Status = asset.Status.ToString(),
                // Ghi chú: Gán trường CategoryId cho đối tượng kết quả.
                CategoryId = asset.CategoryId,
                // Ghi chú: Gán trường CategoryCode cho đối tượng kết quả.
                CategoryCode = asset.Category.Code,
                // Ghi chú: Gán trường CategoryName cho đối tượng kết quả.
                CategoryName = asset.Category.Name,
                // Ghi chú: Gán trường Description cho đối tượng kết quả.
                Description = asset.Description,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = asset.CreatedAt,
                // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                UpdatedAt = asset.UpdatedAt
            })
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();
    }

    // Ghi chú: Lọc dữ liệu, tính phân trang và lấy dữ liệu của trang hiện tại.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<PagedAssetResponseDto> GetPagedAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: ID danh mục dùng để lọc hoặc liên kết tài sản.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        int? categoryId,
        // Ghi chú: Trạng thái dùng để lọc dữ liệu; có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        AssetStatus? status,
        // Ghi chú: Số trang cần lấy.
        int pageNumber,
        // Ghi chú: Số bản ghi muốn hiển thị trên một trang.
        int pageSize
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.Assets
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(asset => asset.Category)
            // Ghi chú: Giữ truy vấn ở dạng có thể nối thêm Where, Skip và Take.
            .AsQueryable();

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Ghi chú: Từ khóa sau khi bỏ khoảng trắng ở đầu và cuối.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(asset =>
                asset.AssetCode.Contains(normalizedKeyword) ||
                asset.Name.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    asset.SerialNumber != null &&
                    asset.SerialNumber.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    asset.Brand != null &&
                    asset.Brand.Contains(normalizedKeyword)
                ) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    asset.Model != null &&
                    asset.Model.Contains(normalizedKeyword)
                ) ||
                asset.Category.Name.Contains(normalizedKeyword) ||
                asset.Category.Code.Contains(normalizedKeyword)
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (categoryId.HasValue)
        {
            query = query.Where(asset =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                asset.CategoryId == categoryId.Value
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (status.HasValue)
        {
            query = query.Where(asset =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                asset.Status == status.Value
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
        if (totalPages == 0)
        {
            pageNumber = 1;
        }
        // Ghi chú: else if kiểm tra điều kiện tiếp theo khi điều kiện trước sai.
        else if (pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        // Ghi chú: Danh sách bản ghi thuộc trang hiện tại.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var items = await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(asset => asset.CreatedAt)
            // Ghi chú: Bỏ qua dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Ghi chú: Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(asset => new AssetResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = asset.Id,
                // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
                AssetCode = asset.AssetCode,
                // Ghi chú: Gán trường Name cho đối tượng kết quả.
                Name = asset.Name,
                // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
                SerialNumber = asset.SerialNumber,
                // Ghi chú: Gán trường Brand cho đối tượng kết quả.
                Brand = asset.Brand,
                // Ghi chú: Gán trường Model cho đối tượng kết quả.
                Model = asset.Model,
                // Ghi chú: Gán trường PurchaseDate cho đối tượng kết quả.
                PurchaseDate = asset.PurchaseDate,
                // Ghi chú: Gán trường PurchasePrice cho đối tượng kết quả.
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate =
                    asset.WarrantyExpirationDate,
                // Ghi chú: Gán trường StatusValue cho đối tượng kết quả.
                StatusValue = (int)asset.Status,
                // Ghi chú: Gán trường Status cho đối tượng kết quả.
                Status = asset.Status.ToString(),
                // Ghi chú: Gán trường CategoryId cho đối tượng kết quả.
                CategoryId = asset.CategoryId,
                // Ghi chú: Gán trường CategoryCode cho đối tượng kết quả.
                CategoryCode = asset.Category.Code,
                // Ghi chú: Gán trường CategoryName cho đối tượng kết quả.
                CategoryName = asset.Category.Name,
                // Ghi chú: Gán trường Description cho đối tượng kết quả.
                Description = asset.Description,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = asset.CreatedAt,
                // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                UpdatedAt = asset.UpdatedAt
            })
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();

        // Ghi chú: Kết quả đếm tài sản theo từng trạng thái.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var statusCounts = await _dbContext.Assets
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Gom các bản ghi thành nhóm theo một giá trị.
            .GroupBy(asset => asset.Status)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(group => new
            {
                // Ghi chú: Gán trường Status cho đối tượng kết quả.
                Status = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(
                item => item.Status,
                item => item.Count
            );

        // Ghi chú: Tổng số tài sản trong database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var totalAssets = statusCounts.Values.Sum();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new PagedAssetResponseDto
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
            // Ghi chú: Gán trường TotalAssets cho đối tượng kết quả.
            TotalAssets = totalAssets,

            AvailableCount =
                statusCounts.GetValueOrDefault(
                    AssetStatus.Available
                ),

            PendingHandoverCount =
                statusCounts.GetValueOrDefault(
                    AssetStatus.PendingHandover
                ),

            MaintenanceCount =
                statusCounts.GetValueOrDefault(
                    AssetStatus.Maintenance
                )
        };
    }

    // Ghi chú: Tìm một bản ghi theo ID và chuyển sang Response DTO.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetResponseDto?> GetByIdAsync(int id)
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await _dbContext.Assets
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lọc các bản ghi thỏa điều kiện.
            .Where(asset => asset.Id == id)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(asset => new AssetResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = asset.Id,
                // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
                AssetCode = asset.AssetCode,
                // Ghi chú: Gán trường Name cho đối tượng kết quả.
                Name = asset.Name,
                // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
                SerialNumber = asset.SerialNumber,
                // Ghi chú: Gán trường Brand cho đối tượng kết quả.
                Brand = asset.Brand,
                // Ghi chú: Gán trường Model cho đối tượng kết quả.
                Model = asset.Model,
                // Ghi chú: Gán trường PurchaseDate cho đối tượng kết quả.
                PurchaseDate = asset.PurchaseDate,
                // Ghi chú: Gán trường PurchasePrice cho đối tượng kết quả.
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate =
                    asset.WarrantyExpirationDate,
                // Ghi chú: Gán trường StatusValue cho đối tượng kết quả.
                StatusValue = (int)asset.Status,
                // Ghi chú: Gán trường Status cho đối tượng kết quả.
                Status = asset.Status.ToString(),
                // Ghi chú: Gán trường CategoryId cho đối tượng kết quả.
                CategoryId = asset.CategoryId,
                // Ghi chú: Gán trường CategoryCode cho đối tượng kết quả.
                CategoryCode = asset.Category.Code,
                // Ghi chú: Gán trường CategoryName cho đối tượng kết quả.
                CategoryName = asset.Category.Name,
                // Ghi chú: Gán trường Description cho đối tượng kết quả.
                Description = asset.Description,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = asset.CreatedAt,
                // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
                UpdatedAt = asset.UpdatedAt
            })
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync();
    }

    // Ghi chú: Kiểm tra nghiệp vụ, tạo Entity mới và lưu xuống database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetResponseDto> CreateAsync(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        CreateAssetDto request
    )
    {
        ValidateDates(
            request.PurchaseDate,
            request.WarrantyExpirationDate
        );

        // Ghi chú: Mã tài sản sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedAssetCode = request.AssetCode
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Serial sau khi được làm sạch và chuẩn hóa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedSerialNumber =
            NormalizeOptionalValue(
                request.SerialNumber,
                true
            );

        // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var category = await _dbContext.AssetCategories
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == request.CategoryId
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (category is null)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Danh mục tài sản không tồn tại."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!category.IsActive)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Không thể thêm thiết bị vào danh mục đã ngừng hoạt động."
            );
        }

        // Ghi chú: Kết quả kiểm tra mã tài sản đã bị trùng hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var assetCodeExists = await _dbContext.Assets
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(asset =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                asset.AssetCode == normalizedAssetCode
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (assetCodeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã tài sản đã tồn tại."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (normalizedSerialNumber is not null)
        {
            // Ghi chú: Kết quả kiểm tra serial đã bị trùng hay chưa.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var serialExists = await _dbContext.Assets
                // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
                .AnyAsync(asset =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    asset.SerialNumber ==
                    normalizedSerialNumber
                );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            if (serialExists)
            {
                // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
                throw new InvalidOperationException(
                    "Serial Number đã tồn tại."
                );
            }
        }

        // Ghi chú: Biến giữ một tài sản đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: new tạo một đối tượng mới trong bộ nhớ.
        var asset = new Asset
        {
            // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
            AssetCode = normalizedAssetCode,
            // Ghi chú: Gán trường Name cho đối tượng kết quả.
            Name = request.Name.Trim(),
            // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
            SerialNumber = normalizedSerialNumber,
            Brand =
                NormalizeOptionalValue(request.Brand),
            Model =
                NormalizeOptionalValue(request.Model),
            // Ghi chú: Gán trường PurchaseDate cho đối tượng kết quả.
            PurchaseDate = request.PurchaseDate,
            // Ghi chú: Gán trường PurchasePrice cho đối tượng kết quả.
            PurchasePrice = request.PurchasePrice,
            WarrantyExpirationDate =
                request.WarrantyExpirationDate,
            // Ghi chú: Gán trường Status cho đối tượng kết quả.
            Status = AssetStatus.Available,
            // Ghi chú: Gán trường CategoryId cho đối tượng kết quả.
            CategoryId = category.Id,
            // Ghi chú: Gán trường Category cho đối tượng kết quả.
            Category = category,
            Description =
                NormalizeOptionalValue(
                    request.Description
                ),
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = DateTime.UtcNow
        };

        // Ghi chú: Đánh dấu Entity mới để EF Core thêm vào database khi SaveChanges.
        _dbContext.Assets.Add(asset);
        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(asset);
    }

    // Ghi chú: Tìm bản ghi, kiểm tra nghiệp vụ rồi cập nhật database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetResponseDto?> UpdateAsync(
        // Ghi chú: ID của bản ghi cần tìm hoặc xử lý.
        int id,
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        UpdateAssetDto request
    )
    {
        ValidateDates(
            request.PurchaseDate,
            request.WarrantyExpirationDate
        );

        // Ghi chú: Biến giữ một tài sản đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var asset = await _dbContext.Assets
            // Ghi chú: Lấy thêm dữ liệu liên quan ở bảng khác.
            .Include(item => item.Category)
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (asset is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var category = await _dbContext.AssetCategories
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == request.CategoryId
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (category is null)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Danh mục tài sản không tồn tại."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!category.IsActive)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Không thể chuyển thiết bị vào danh mục đã ngừng hoạt động."
            );
        }

        // Ghi chú: Mã tài sản sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedAssetCode = request.AssetCode
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Serial sau khi được làm sạch và chuẩn hóa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedSerialNumber =
            NormalizeOptionalValue(
                request.SerialNumber,
                true
            );

        // Ghi chú: Kết quả kiểm tra mã tài sản đã bị trùng hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var assetCodeExists = await _dbContext.Assets
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.AssetCode ==
                    // Ghi chú: && yêu cầu cả hai điều kiện đều đúng.
                    normalizedAssetCode &&
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                item.Id != id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (assetCodeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã tài sản đã được sử dụng bởi thiết bị khác."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (normalizedSerialNumber is not null)
        {
            // Ghi chú: Kết quả kiểm tra serial đã bị trùng hay chưa.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var serialExists = await _dbContext.Assets
                // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
                .AnyAsync(item =>
                    // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                    item.SerialNumber ==
                        normalizedSerialNumber &&
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    item.Id != id
                );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            if (serialExists)
            {
                // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
                throw new InvalidOperationException(
                    "Serial Number đã được sử dụng bởi thiết bị khác."
                );
            }
        }

        // Ghi chú: Gán giá trị mới cho asset.AssetCode.
        asset.AssetCode = normalizedAssetCode;
        // Ghi chú: Gán giá trị mới cho asset.Name.
        asset.Name = request.Name.Trim();
        // Ghi chú: Gán giá trị mới cho asset.SerialNumber.
        asset.SerialNumber = normalizedSerialNumber;
        // Ghi chú: Gán giá trị mới cho asset.Brand.
        asset.Brand =
            NormalizeOptionalValue(request.Brand);
        // Ghi chú: Gán giá trị mới cho asset.Model.
        asset.Model =
            NormalizeOptionalValue(request.Model);
        // Ghi chú: Gán giá trị mới cho asset.PurchaseDate.
        asset.PurchaseDate = request.PurchaseDate;
        // Ghi chú: Gán giá trị mới cho asset.PurchasePrice.
        asset.PurchasePrice = request.PurchasePrice;
        // Ghi chú: Gán giá trị mới cho asset.WarrantyExpirationDate.
        asset.WarrantyExpirationDate =
            request.WarrantyExpirationDate;
        // Ghi chú: Gán giá trị mới cho asset.CategoryId.
        asset.CategoryId = category.Id;
        // Ghi chú: Gán giá trị mới cho asset.Category.
        asset.Category = category;
        // Ghi chú: Gán giá trị mới cho asset.Status.
        asset.Status = request.Status;
        // Ghi chú: Gán giá trị mới cho asset.Description.
        asset.Description =
            NormalizeOptionalValue(
                request.Description
            );
        // Ghi chú: Gán giá trị mới cho asset.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        asset.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(asset);
    }

    // Ghi chú: Kiểm tra trạng thái rồi chuyển tài sản sang thanh lý.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<bool> LiquidateAsync(int id)
    {
        // Ghi chú: Biến giữ một tài sản đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var asset = await _dbContext.Assets
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (asset is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return false;
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (asset.Status == AssetStatus.InUse)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Không thể thanh lý thiết bị đang được sử dụng."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (
            // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
            asset.Status ==
            AssetStatus.PendingHandover
        )
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Không thể thanh lý thiết bị đang chờ bàn giao."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (
            // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
            asset.Status ==
            AssetStatus.Liquidated
        )
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Thiết bị đã được thanh lý trước đó."
            );
        }

        // Ghi chú: Gán giá trị mới cho asset.Status.
        asset.Status = AssetStatus.Liquidated;
        // Ghi chú: Gán giá trị mới cho asset.UpdatedAt.
        // Ghi chú: DateTime.UtcNow lấy thời gian UTC hiện tại.
        asset.UpdatedAt = DateTime.UtcNow;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return true;
    }

    // Ghi chú: Kiểm tra ngày mua và ngày hết bảo hành có hợp lệ không.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static void ValidateDates(
        // Ghi chú: Ngày mua cần kiểm tra.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        DateTime? purchaseDate,
        // Ghi chú: Ngày hết bảo hành cần kiểm tra.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        DateTime? warrantyExpirationDate
    )
    {
        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (
            warrantyExpirationDate.HasValue &&
            !purchaseDate.HasValue
        )
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Phải nhập ngày mua khi có ngày hết hạn bảo hành."
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (
            purchaseDate.HasValue &&
            warrantyExpirationDate.HasValue &&
            warrantyExpirationDate.Value.Date <=
            purchaseDate.Value.Date
        )
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Ngày hết hạn bảo hành phải sau ngày mua."
            );
        }
    }

    // Ghi chú: Làm sạch chuỗi tùy chọn: rỗng thành null, có dữ liệu thì Trim.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static string? NormalizeOptionalValue(
        // Ghi chú: Chuỗi đầu vào cần làm sạch.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? value,
        // Ghi chú: Cho biết chuỗi có cần chuyển thành chữ hoa hay không.
        bool convertToUppercase = false
    )
    {
        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (string.IsNullOrWhiteSpace(value))
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: Chuỗi sau khi bỏ khoảng trắng thừa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedValue = value.Trim();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return convertToUppercase
            ? normalizedValue.ToUpperInvariant()
            : normalizedValue;
    }

    // Ghi chú: Chuyển Entity thành Response DTO để trả cho Frontend.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static AssetResponseDto MapToResponse(
        // Ghi chú: Entity tài sản cần chuyển sang DTO.
        Asset asset
    )
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new AssetResponseDto
        {
            // Ghi chú: Gán trường Id cho đối tượng kết quả.
            Id = asset.Id,
            // Ghi chú: Gán trường AssetCode cho đối tượng kết quả.
            AssetCode = asset.AssetCode,
            // Ghi chú: Gán trường Name cho đối tượng kết quả.
            Name = asset.Name,
            // Ghi chú: Gán trường SerialNumber cho đối tượng kết quả.
            SerialNumber = asset.SerialNumber,
            // Ghi chú: Gán trường Brand cho đối tượng kết quả.
            Brand = asset.Brand,
            // Ghi chú: Gán trường Model cho đối tượng kết quả.
            Model = asset.Model,
            // Ghi chú: Gán trường PurchaseDate cho đối tượng kết quả.
            PurchaseDate = asset.PurchaseDate,
            // Ghi chú: Gán trường PurchasePrice cho đối tượng kết quả.
            PurchasePrice = asset.PurchasePrice,
            WarrantyExpirationDate =
                asset.WarrantyExpirationDate,
            // Ghi chú: Gán trường StatusValue cho đối tượng kết quả.
            StatusValue = (int)asset.Status,
            // Ghi chú: Gán trường Status cho đối tượng kết quả.
            Status = asset.Status.ToString(),
            // Ghi chú: Gán trường CategoryId cho đối tượng kết quả.
            CategoryId = asset.CategoryId,
            // Ghi chú: Gán trường CategoryCode cho đối tượng kết quả.
            CategoryCode = asset.Category.Code,
            // Ghi chú: Gán trường CategoryName cho đối tượng kết quả.
            CategoryName = asset.Category.Name,
            // Ghi chú: Gán trường Description cho đối tượng kết quả.
            Description = asset.Description,
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = asset.CreatedAt,
            // Ghi chú: Gán trường UpdatedAt cho đối tượng kết quả.
            UpdatedAt = asset.UpdatedAt
        };
    }
}
