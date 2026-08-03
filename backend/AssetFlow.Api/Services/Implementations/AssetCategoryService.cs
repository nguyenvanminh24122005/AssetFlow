// Ghi chú: using nhập namespace AssetFlow.Api.Data để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Data;
// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Categories để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Categories;
// Ghi chú: using nhập namespace AssetFlow.Api.Entities để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Entities;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Implementations.
namespace AssetFlow.Api.Services.Implementations;

// Ghi chú: Service xử lý nghiệp vụ danh mục tài sản.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetCategoryService : IAssetCategoryService
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _dbContext chỉ được gán khi khởi tạo.
    // Ghi chú: _dbContext giữ đối tượng AssetFlowDbContext để lớp sử dụng.
    private readonly AssetFlowDbContext _dbContext;

    // Ghi chú: Constructor nhận DbContext để Service đọc và ghi dữ liệu SQL Server.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetCategoryService(AssetFlowDbContext dbContext)
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _dbContext = dbContext;
    }

    // Ghi chú: Tạo truy vấn, áp dụng bộ lọc rồi lấy toàn bộ kết quả phù hợp.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<IReadOnlyList<AssetCategoryResponseDto>> GetAllAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
        // Ghi chú: Bộ lọc trạng thái hoạt động; null nghĩa là không lọc.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        bool? isActive
    )
    {
        // Ghi chú: Biến query giữ câu truy vấn và được bổ sung điều kiện từng bước.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var query = _dbContext.AssetCategories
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
            query = query.Where(category =>
                // Ghi chú: || chỉ cần một trong các điều kiện đúng.
                category.Code.Contains(normalizedKeyword) ||
                category.Name.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    category.Description != null &&
                    category.Description.Contains(normalizedKeyword)
                )
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (isActive.HasValue)
        {
            query = query.Where(category =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                category.IsActive == isActive.Value
            );
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(category => category.CreatedAt)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(category => new AssetCategoryResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = category.Id,
                // Ghi chú: Gán trường Code cho đối tượng kết quả.
                Code = category.Code,
                // Ghi chú: Gán trường Name cho đối tượng kết quả.
                Name = category.Name,
                // Ghi chú: Gán trường Description cho đối tượng kết quả.
                Description = category.Description,
                // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                IsActive = category.IsActive,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = category.CreatedAt,
                // Ghi chú: Gán trường AssetCount cho đối tượng kết quả.
                AssetCount = category.Assets.Count
            })
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();
    }

    // Ghi chú: Lọc dữ liệu, tính phân trang và lấy dữ liệu của trang hiện tại.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<PagedAssetCategoryResponseDto> GetPagedAsync(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        string? keyword,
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
        var query = _dbContext.AssetCategories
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

            query = query.Where(category =>
                category.Code.Contains(normalizedKeyword) ||
                category.Name.Contains(normalizedKeyword) ||
                (
                    // Ghi chú: != kiểm tra hai giá trị khác nhau.
                    category.Description != null &&
                    category.Description.Contains(normalizedKeyword)
                )
            );
        }

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: HasValue kiểm tra kiểu nullable có đang chứa giá trị hay không.
        if (isActive.HasValue)
        {
            query = query.Where(category =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                category.IsActive == isActive.Value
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
        if (
            // Ghi chú: && yêu cầu cả hai điều kiện đều đúng.
            totalPages > 0 &&
            pageNumber > totalPages
        )
        {
            pageNumber = totalPages;
        }

        // Ghi chú: Danh sách bản ghi thuộc trang hiện tại.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var items = await query
            // Ghi chú: Sắp xếp giảm dần, thường để dữ liệu mới nhất đứng trước.
            .OrderByDescending(category => category.CreatedAt)
            // Ghi chú: Bỏ qua dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Ghi chú: Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(category => new AssetCategoryResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = category.Id,
                // Ghi chú: Gán trường Code cho đối tượng kết quả.
                Code = category.Code,
                // Ghi chú: Gán trường Name cho đối tượng kết quả.
                Name = category.Name,
                // Ghi chú: Gán trường Description cho đối tượng kết quả.
                Description = category.Description,
                // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                IsActive = category.IsActive,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = category.CreatedAt,
                // Ghi chú: Gán trường AssetCount cho đối tượng kết quả.
                AssetCount = category.Assets.Count
            })
            // Ghi chú: Thực thi truy vấn bất đồng bộ và trả về danh sách.
            .ToListAsync();

        // Ghi chú: Tổng số danh mục trong database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var totalCategories =
            await _dbContext.AssetCategories
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync();

        // Ghi chú: Số bản ghi đang hoạt động hoặc phiếu chưa hoàn tất việc trả.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var activeCount =
            await _dbContext.AssetCategories
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync(category =>
                    category.IsActive
                );

        // Ghi chú: Số danh mục đang có tài sản.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var categoriesWithAssetsCount =
            await _dbContext.AssetCategories
                // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
                .AsNoTracking()
                // Ghi chú: Đếm số bản ghi bằng truy vấn bất đồng bộ.
                .CountAsync(category =>
                    category.Assets.Any()
                );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new PagedAssetCategoryResponseDto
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
            // Ghi chú: Gán trường TotalCategories cho đối tượng kết quả.
            TotalCategories = totalCategories,
            // Ghi chú: Gán trường ActiveCount cho đối tượng kết quả.
            ActiveCount = activeCount,
            InactiveCount =
                totalCategories - activeCount,
            CategoriesWithAssetsCount =
                categoriesWithAssetsCount
        };
    }

    // Ghi chú: Tìm một bản ghi theo ID và chuyển sang Response DTO.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetCategoryResponseDto?> GetByIdAsync(int id)
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return await _dbContext.AssetCategories
            // Ghi chú: Chỉ đọc dữ liệu nên EF Core không cần theo dõi thay đổi.
            .AsNoTracking()
            // Ghi chú: Lọc các bản ghi thỏa điều kiện.
            .Where(category => category.Id == id)
            // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
            .Select(category => new AssetCategoryResponseDto
            {
                // Ghi chú: Gán trường Id cho đối tượng kết quả.
                Id = category.Id,
                // Ghi chú: Gán trường Code cho đối tượng kết quả.
                Code = category.Code,
                // Ghi chú: Gán trường Name cho đối tượng kết quả.
                Name = category.Name,
                // Ghi chú: Gán trường Description cho đối tượng kết quả.
                Description = category.Description,
                // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
                IsActive = category.IsActive,
                // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
                CreatedAt = category.CreatedAt,
                // Ghi chú: Gán trường AssetCount cho đối tượng kết quả.
                AssetCount = category.Assets.Count
            })
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync();
    }

    // Ghi chú: Kiểm tra nghiệp vụ, tạo Entity mới và lưu xuống database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetCategoryResponseDto> CreateAsync(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        CreateAssetCategoryDto request
    )
    {
        // Ghi chú: Mã sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedCode = request.Code
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Kết quả kiểm tra mã đã tồn tại trong database hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var codeExists = await _dbContext.AssetCategories
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(category =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                category.Code == normalizedCode
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (codeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã danh mục đã tồn tại."
            );
        }

        // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: new tạo một đối tượng mới trong bộ nhớ.
        var category = new AssetCategory
        {
            // Ghi chú: Gán trường Code cho đối tượng kết quả.
            Code = normalizedCode,
            // Ghi chú: Gán trường Name cho đối tượng kết quả.
            Name = request.Name.Trim(),
            Description =
                string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
            // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
            IsActive = true,
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = DateTime.UtcNow
        };

        // Ghi chú: Đánh dấu Entity mới để EF Core thêm vào database khi SaveChanges.
        _dbContext.AssetCategories.Add(category);
        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(category);
    }

    // Ghi chú: Tìm bản ghi, kiểm tra nghiệp vụ rồi cập nhật database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<AssetCategoryResponseDto?> UpdateAsync(
        // Ghi chú: ID của bản ghi cần tìm hoặc xử lý.
        int id,
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        UpdateAssetCategoryDto request
    )
    {
        // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var category = await _dbContext.AssetCategories
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (category is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return null;
        }

        // Ghi chú: Mã sau khi Trim và chuyển thành chữ hoa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var normalizedCode = request.Code
            .Trim()
            .ToUpperInvariant();

        // Ghi chú: Kết quả kiểm tra mã đã tồn tại trong database hay chưa.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var codeExists = await _dbContext.AssetCategories
            // Ghi chú: Kiểm tra database có bản ghi thỏa điều kiện hay không.
            .AnyAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Code == normalizedCode &&
                // Ghi chú: != kiểm tra hai giá trị khác nhau.
                item.Id != id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        if (codeExists)
        {
            // Ghi chú: throw dừng xử lý và báo lỗi nghiệp vụ cho Controller hoặc Exception Handler.
            throw new InvalidOperationException(
                "Mã danh mục đã được sử dụng bởi danh mục khác."
            );
        }

        // Ghi chú: Gán giá trị mới cho category.Code.
        category.Code = normalizedCode;
        // Ghi chú: Gán giá trị mới cho category.Name.
        category.Name = request.Name.Trim();
        // Ghi chú: Gán giá trị mới cho category.Description.
        category.Description =
            string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();
        // Ghi chú: Gán giá trị mới cho category.IsActive.
        category.IsActive = request.IsActive;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return MapToResponse(category);
    }

    // Ghi chú: Tìm bản ghi và đổi trạng thái hoạt động thành false.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<bool> DeactivateAsync(int id)
    {
        // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var category = await _dbContext.AssetCategories
            // Ghi chú: Lấy bản ghi đầu tiên; không có thì trả null.
            .FirstOrDefaultAsync(item =>
                // Ghi chú: == so sánh hai giá trị có bằng nhau hay không; đây không phải phép gán.
                item.Id == id
            );

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (category is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return false;
        }

        // Ghi chú: Gán giá trị mới cho category.IsActive.
        category.IsActive = false;

        // Ghi chú: Lưu toàn bộ thay đổi đang được DbContext theo dõi xuống SQL Server.
        // Ghi chú: await chờ SQL Server lưu xong trước khi trả kết quả.
        await _dbContext.SaveChangesAsync();

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return true;
    }

    // Ghi chú: Chuyển Entity thành Response DTO để trả cho Frontend.
    // Ghi chú: private nghĩa là hàm phụ chỉ được dùng bên trong lớp này.
    // Ghi chú: static nghĩa là hàm không cần tạo đối tượng lớp để gọi.
    private static AssetCategoryResponseDto MapToResponse(
        // Ghi chú: Entity danh mục cần chuyển sang DTO.
        AssetCategory category
    )
    {
        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return new AssetCategoryResponseDto
        {
            // Ghi chú: Gán trường Id cho đối tượng kết quả.
            Id = category.Id,
            // Ghi chú: Gán trường Code cho đối tượng kết quả.
            Code = category.Code,
            // Ghi chú: Gán trường Name cho đối tượng kết quả.
            Name = category.Name,
            // Ghi chú: Gán trường Description cho đối tượng kết quả.
            Description = category.Description,
            // Ghi chú: Gán trường IsActive cho đối tượng kết quả.
            IsActive = category.IsActive,
            // Ghi chú: Gán trường CreatedAt cho đối tượng kết quả.
            CreatedAt = category.CreatedAt,
            // Ghi chú: Gán trường AssetCount cho đối tượng kết quả.
            AssetCount = category.Assets?.Count ?? 0
        };
    }
}
