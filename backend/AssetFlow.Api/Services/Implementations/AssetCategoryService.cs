using AssetFlow.Api.Data;
using AssetFlow.Api.DTOs.Categories;
using AssetFlow.Api.Entities;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetFlow.Api.Services.Implementations;

// Xử lý nghiệp vụ danh mục và dùng DbContext làm việc với database.
public class AssetCategoryService : IAssetCategoryService
{
    // Dùng để đọc và lưu dữ liệu trong SQL Server.
    private readonly AssetFlowDbContext _dbContext;

    // Nhận DbContext từ Dependency Injection.
    public AssetCategoryService(AssetFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Lấy, tìm kiếm và lọc danh sách danh mục.
    public async Task<IReadOnlyList<AssetCategoryResponseDto>> GetAllAsync(
        string? keyword,
        bool? isActive
    )
    {
        // Tạo truy vấn từ bảng, chưa lấy dữ liệu ngay.
        var query = _dbContext.AssetCategories
            .AsNoTracking()
            .AsQueryable();

        // Có từ khóa thì mới thêm điều kiện tìm kiếm.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ khoảng trắng thừa ở đầu và cuối.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(category =>
                category.Code.Contains(normalizedKeyword) ||
                category.Name.Contains(normalizedKeyword) ||
                (
                    category.Description != null &&
                    category.Description.Contains(normalizedKeyword)
                )
            );
        }

        if (isActive.HasValue)
        {
            query = query.Where(category =>
                category.IsActive == isActive.Value
            );
        }

        return await query
            .OrderByDescending(category => category.CreatedAt)
            .Select(category => new AssetCategoryResponseDto
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                AssetCount = category.Assets.Count
            })
            .ToListAsync();
    }

    // Lấy danh mục theo trang và tính số liệu thống kê.
    public async Task<PagedAssetCategoryResponseDto> GetPagedAsync(
        string? keyword,
        bool? isActive,
        int pageNumber,
        int pageSize
    )
    {
        // Tạo truy vấn từ bảng, chưa lấy dữ liệu ngay.
        var query = _dbContext.AssetCategories
            .AsNoTracking()
            .AsQueryable();

        // Có từ khóa thì mới thêm điều kiện tìm kiếm.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ khoảng trắng thừa ở đầu và cuối.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(category =>
                category.Code.Contains(normalizedKeyword) ||
                category.Name.Contains(normalizedKeyword) ||
                (
                    category.Description != null &&
                    category.Description.Contains(normalizedKeyword)
                )
            );
        }

        if (isActive.HasValue)
        {
            query = query.Where(category =>
                category.IsActive == isActive.Value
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

        if (
            totalPages > 0 &&
            pageNumber > totalPages
        )
        {
            pageNumber = totalPages;
        }

        var items = await query
            .OrderByDescending(category => category.CreatedAt)
            // Bỏ dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            .Select(category => new AssetCategoryResponseDto
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                AssetCount = category.Assets.Count
            })
            .ToListAsync();

        var totalCategories =
            await _dbContext.AssetCategories
                .AsNoTracking()
                .CountAsync();

        var activeCount =
            await _dbContext.AssetCategories
                .AsNoTracking()
                .CountAsync(category =>
                    category.IsActive
                );

        var categoriesWithAssetsCount =
            await _dbContext.AssetCategories
                .AsNoTracking()
                .CountAsync(category =>
                    category.Assets.Any()
                );

        return new PagedAssetCategoryResponseDto
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            TotalCategories = totalCategories,
            ActiveCount = activeCount,
            InactiveCount =
                totalCategories - activeCount,
            CategoriesWithAssetsCount =
                categoriesWithAssetsCount
        };
    }

    // Tìm một danh mục theo ID; không có thì trả null.
    public async Task<AssetCategoryResponseDto?> GetByIdAsync(int id)
    {
        return await _dbContext.AssetCategories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new AssetCategoryResponseDto
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                AssetCount = category.Assets.Count
            })
            .FirstOrDefaultAsync();
    }

    // Chuẩn hóa mã, kiểm tra trùng và thêm danh mục mới.
    public async Task<AssetCategoryResponseDto> CreateAsync(
        CreateAssetCategoryDto request
    )
    {
        // Chuẩn hóa mã để tránh khác nhau do khoảng trắng hoặc chữ thường.
        var normalizedCode = request.Code
            .Trim()
            .ToUpperInvariant();

        // Kiểm tra mã đã được dùng trong database chưa.
        var codeExists = await _dbContext.AssetCategories
            .AnyAsync(category =>
                category.Code == normalizedCode
            );

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Mã danh mục đã tồn tại."
            );
        }

        var category = new AssetCategory
        {
            Code = normalizedCode,
            Name = request.Name.Trim(),
            Description =
                string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Đánh dấu Entity mới cần được INSERT.
        _dbContext.AssetCategories.Add(category);
        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return MapToResponse(category);
    }

    // Tìm danh mục, kiểm tra trùng mã rồi cập nhật.
    public async Task<AssetCategoryResponseDto?> UpdateAsync(
        int id,
        UpdateAssetCategoryDto request
    )
    {
        var category = await _dbContext.AssetCategories
            .FirstOrDefaultAsync(item =>
                item.Id == id
            );

        if (category is null)
        {
            return null;
        }

        var normalizedCode = request.Code
            .Trim()
            .ToUpperInvariant();

        var codeExists = await _dbContext.AssetCategories
            .AnyAsync(item =>
                item.Code == normalizedCode &&
                item.Id != id
            );

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Mã danh mục đã được sử dụng bởi danh mục khác."
            );
        }

        category.Code = normalizedCode;
        category.Name = request.Name.Trim();
        category.Description =
            string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();
        category.IsActive = request.IsActive;

        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return MapToResponse(category);
    }

    // Ngừng hoạt động danh mục bằng cách đổi IsActive thành false.
    public async Task<bool> DeactivateAsync(int id)
    {
        var category = await _dbContext.AssetCategories
            .FirstOrDefaultAsync(item =>
                item.Id == id
            );

        if (category is null)
        {
            return false;
        }

        // Xóa mềm: chỉ đổi trạng thái, vẫn giữ lịch sử dữ liệu.
        category.IsActive = false;

        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return true;
    }

    // Chuyển Entity thành DTO chỉ chứa dữ liệu cần trả.
    private static AssetCategoryResponseDto MapToResponse(
        AssetCategory category
    )
    {
        return new AssetCategoryResponseDto
        {
            Id = category.Id,
            Code = category.Code,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt,
            AssetCount = category.Assets?.Count ?? 0
        };
    }
}
