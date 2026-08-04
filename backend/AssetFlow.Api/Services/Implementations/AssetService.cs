using AssetFlow.Api.Data;
using AssetFlow.Api.DTOs.Assets;
using AssetFlow.Api.Entities;
using AssetFlow.Api.Enums;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetFlow.Api.Services.Implementations;

// Xử lý nghiệp vụ tài sản và truy cập SQL Server qua DbContext.
public class AssetService : IAssetService
{
    // Dùng để đọc và lưu dữ liệu trong SQL Server.
    private readonly AssetFlowDbContext _dbContext;

    // Nhận DbContext từ Dependency Injection.
    public AssetService(AssetFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Lấy, tìm kiếm và lọc danh sách tài sản.
    public async Task<IReadOnlyList<AssetResponseDto>> GetAllAsync(
        string? keyword,
        int? categoryId,
        AssetStatus? status
    )
    {
        // Tạo truy vấn từ bảng, chưa lấy dữ liệu ngay.
        var query = _dbContext.Assets
            .AsNoTracking()
            .Include(asset => asset.Category)
            .AsQueryable();

        // Có từ khóa thì mới thêm điều kiện tìm kiếm.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ khoảng trắng thừa ở đầu và cuối.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(asset =>
                asset.AssetCode.Contains(normalizedKeyword) ||
                asset.Name.Contains(normalizedKeyword) ||
                (
                    asset.SerialNumber != null &&
                    asset.SerialNumber.Contains(normalizedKeyword)
                ) ||
                (
                    asset.Brand != null &&
                    asset.Brand.Contains(normalizedKeyword)
                ) ||
                (
                    asset.Model != null &&
                    asset.Model.Contains(normalizedKeyword)
                )
            );
        }

        if (categoryId.HasValue)
        {
            query = query.Where(asset =>
                asset.CategoryId == categoryId.Value
            );
        }

        if (status.HasValue)
        {
            query = query.Where(asset =>
                asset.Status == status.Value
            );
        }

        return await query
            .OrderByDescending(asset => asset.CreatedAt)
            .Select(asset => new AssetResponseDto
            {
                Id = asset.Id,
                AssetCode = asset.AssetCode,
                Name = asset.Name,
                SerialNumber = asset.SerialNumber,
                Brand = asset.Brand,
                Model = asset.Model,
                PurchaseDate = asset.PurchaseDate,
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate =
                    asset.WarrantyExpirationDate,
                StatusValue = (int)asset.Status,
                Status = asset.Status.ToString(),
                CategoryId = asset.CategoryId,
                CategoryCode = asset.Category.Code,
                CategoryName = asset.Category.Name,
                Description = asset.Description,
                CreatedAt = asset.CreatedAt,
                UpdatedAt = asset.UpdatedAt
            })
            .ToListAsync();
    }

    // Lấy tài sản theo trang và tính thống kê trạng thái.
    public async Task<PagedAssetResponseDto> GetPagedAsync(
        string? keyword,
        int? categoryId,
        AssetStatus? status,
        int pageNumber,
        int pageSize
    )
    {
        // Tạo truy vấn từ bảng, chưa lấy dữ liệu ngay.
        var query = _dbContext.Assets
            .AsNoTracking()
            .Include(asset => asset.Category)
            .AsQueryable();

        // Có từ khóa thì mới thêm điều kiện tìm kiếm.
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ khoảng trắng thừa ở đầu và cuối.
            var normalizedKeyword = keyword.Trim();

            query = query.Where(asset =>
                asset.AssetCode.Contains(normalizedKeyword) ||
                asset.Name.Contains(normalizedKeyword) ||
                (
                    asset.SerialNumber != null &&
                    asset.SerialNumber.Contains(normalizedKeyword)
                ) ||
                (
                    asset.Brand != null &&
                    asset.Brand.Contains(normalizedKeyword)
                ) ||
                (
                    asset.Model != null &&
                    asset.Model.Contains(normalizedKeyword)
                ) ||
                asset.Category.Name.Contains(normalizedKeyword) ||
                asset.Category.Code.Contains(normalizedKeyword)
            );
        }

        if (categoryId.HasValue)
        {
            query = query.Where(asset =>
                asset.CategoryId == categoryId.Value
            );
        }

        if (status.HasValue)
        {
            query = query.Where(asset =>
                asset.Status == status.Value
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

        if (totalPages == 0)
        {
            pageNumber = 1;
        }
        else if (pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        var items = await query
            .OrderByDescending(asset => asset.CreatedAt)
            // Bỏ dữ liệu của các trang trước.
            .Skip((pageNumber - 1) * pageSize)
            // Lấy đúng số bản ghi của trang hiện tại.
            .Take(pageSize)
            .Select(asset => new AssetResponseDto
            {
                Id = asset.Id,
                AssetCode = asset.AssetCode,
                Name = asset.Name,
                SerialNumber = asset.SerialNumber,
                Brand = asset.Brand,
                Model = asset.Model,
                PurchaseDate = asset.PurchaseDate,
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate =
                    asset.WarrantyExpirationDate,
                StatusValue = (int)asset.Status,
                Status = asset.Status.ToString(),
                CategoryId = asset.CategoryId,
                CategoryCode = asset.Category.Code,
                CategoryName = asset.Category.Name,
                Description = asset.Description,
                CreatedAt = asset.CreatedAt,
                UpdatedAt = asset.UpdatedAt
            })
            .ToListAsync();

        var statusCounts = await _dbContext.Assets
            .AsNoTracking()
            .GroupBy(asset => asset.Status)
            .Select(group => new
            {
                Status = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(
                item => item.Status,
                item => item.Count
            );

        var totalAssets = statusCounts.Values.Sum();

        return new PagedAssetResponseDto
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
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

    // Tìm tài sản theo ID và lấy kèm danh mục.
    public async Task<AssetResponseDto?> GetByIdAsync(int id)
    {
        return await _dbContext.Assets
            .AsNoTracking()
            .Where(asset => asset.Id == id)
            .Select(asset => new AssetResponseDto
            {
                Id = asset.Id,
                AssetCode = asset.AssetCode,
                Name = asset.Name,
                SerialNumber = asset.SerialNumber,
                Brand = asset.Brand,
                Model = asset.Model,
                PurchaseDate = asset.PurchaseDate,
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate =
                    asset.WarrantyExpirationDate,
                StatusValue = (int)asset.Status,
                Status = asset.Status.ToString(),
                CategoryId = asset.CategoryId,
                CategoryCode = asset.Category.Code,
                CategoryName = asset.Category.Name,
                Description = asset.Description,
                CreatedAt = asset.CreatedAt,
                UpdatedAt = asset.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    // Kiểm tra dữ liệu rồi tạo tài sản ở trạng thái Available.
    public async Task<AssetResponseDto> CreateAsync(
        CreateAssetDto request
    )
    {
        // Kiểm tra quan hệ giữa ngày mua và ngày bảo hành.
        ValidateDates(
            request.PurchaseDate,
            request.WarrantyExpirationDate
        );

        // Chuẩn hóa mã tài sản thành chữ hoa.
        var normalizedAssetCode = request.AssetCode
            .Trim()
            .ToUpperInvariant();

        var normalizedSerialNumber =
            NormalizeOptionalValue(
                request.SerialNumber,
                true
            );

        // Kiểm tra danh mục tồn tại và còn hoạt động.
        var category = await _dbContext.AssetCategories
            .FirstOrDefaultAsync(item =>
                item.Id == request.CategoryId
            );

        if (category is null)
        {
            throw new InvalidOperationException(
                "Danh mục tài sản không tồn tại."
            );
        }

        if (!category.IsActive)
        {
            throw new InvalidOperationException(
                "Không thể thêm thiết bị vào danh mục đã ngừng hoạt động."
            );
        }

        // Kiểm tra mã tài sản có bị trùng không.
        var assetCodeExists = await _dbContext.Assets
            .AnyAsync(asset =>
                asset.AssetCode == normalizedAssetCode
            );

        if (assetCodeExists)
        {
            throw new InvalidOperationException(
                "Mã tài sản đã tồn tại."
            );
        }

        if (normalizedSerialNumber is not null)
        {
            var serialExists = await _dbContext.Assets
                .AnyAsync(asset =>
                    asset.SerialNumber ==
                    normalizedSerialNumber
                );

            if (serialExists)
            {
                throw new InvalidOperationException(
                    "Serial Number đã tồn tại."
                );
            }
        }

        var asset = new Asset
        {
            AssetCode = normalizedAssetCode,
            Name = request.Name.Trim(),
            SerialNumber = normalizedSerialNumber,
            Brand =
                NormalizeOptionalValue(request.Brand),
            Model =
                NormalizeOptionalValue(request.Model),
            PurchaseDate = request.PurchaseDate,
            PurchasePrice = request.PurchasePrice,
            WarrantyExpirationDate =
                request.WarrantyExpirationDate,
            Status = AssetStatus.Available,
            CategoryId = category.Id,
            Category = category,
            Description =
                NormalizeOptionalValue(
                    request.Description
                ),
            CreatedAt = DateTime.UtcNow
        };

        // Đánh dấu tài sản mới cần được INSERT.
        _dbContext.Assets.Add(asset);
        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return MapToResponse(asset);
    }

    // Tìm, kiểm tra và cập nhật thông tin tài sản.
    public async Task<AssetResponseDto?> UpdateAsync(
        int id,
        UpdateAssetDto request
    )
    {
        ValidateDates(
            request.PurchaseDate,
            request.WarrantyExpirationDate
        );

        var asset = await _dbContext.Assets
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item =>
                item.Id == id
            );

        if (asset is null)
        {
            return null;
        }

        var category = await _dbContext.AssetCategories
            .FirstOrDefaultAsync(item =>
                item.Id == request.CategoryId
            );

        if (category is null)
        {
            throw new InvalidOperationException(
                "Danh mục tài sản không tồn tại."
            );
        }

        if (!category.IsActive)
        {
            throw new InvalidOperationException(
                "Không thể chuyển thiết bị vào danh mục đã ngừng hoạt động."
            );
        }

        var normalizedAssetCode = request.AssetCode
            .Trim()
            .ToUpperInvariant();

        var normalizedSerialNumber =
            NormalizeOptionalValue(
                request.SerialNumber,
                true
            );

        var assetCodeExists = await _dbContext.Assets
            .AnyAsync(item =>
                item.AssetCode ==
                    normalizedAssetCode &&
                item.Id != id
            );

        if (assetCodeExists)
        {
            throw new InvalidOperationException(
                "Mã tài sản đã được sử dụng bởi thiết bị khác."
            );
        }

        if (normalizedSerialNumber is not null)
        {
            var serialExists = await _dbContext.Assets
                .AnyAsync(item =>
                    item.SerialNumber ==
                        normalizedSerialNumber &&
                    item.Id != id
                );

            if (serialExists)
            {
                throw new InvalidOperationException(
                    "Serial Number đã được sử dụng bởi thiết bị khác."
                );
            }
        }

        asset.AssetCode = normalizedAssetCode;
        asset.Name = request.Name.Trim();
        asset.SerialNumber = normalizedSerialNumber;
        asset.Brand =
            NormalizeOptionalValue(request.Brand);
        asset.Model =
            NormalizeOptionalValue(request.Model);
        asset.PurchaseDate = request.PurchaseDate;
        asset.PurchasePrice = request.PurchasePrice;
        asset.WarrantyExpirationDate =
            request.WarrantyExpirationDate;
        asset.CategoryId = category.Id;
        asset.Category = category;
        asset.Status = request.Status;
        asset.Description =
            NormalizeOptionalValue(
                request.Description
            );
        asset.UpdatedAt = DateTime.UtcNow;

        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return MapToResponse(asset);
    }

    // Kiểm tra trạng thái rồi chuyển tài sản sang Liquidated.
    public async Task<bool> LiquidateAsync(int id)
    {
        var asset = await _dbContext.Assets
            .FirstOrDefaultAsync(item =>
                item.Id == id
            );

        if (asset is null)
        {
            return false;
        }

        if (asset.Status == AssetStatus.InUse)
        {
            throw new InvalidOperationException(
                "Không thể thanh lý thiết bị đang được sử dụng."
            );
        }

        if (
            asset.Status ==
            AssetStatus.PendingHandover
        )
        {
            throw new InvalidOperationException(
                "Không thể thanh lý thiết bị đang chờ bàn giao."
            );
        }

        if (
            asset.Status ==
            AssetStatus.Liquidated
        )
        {
            throw new InvalidOperationException(
                "Thiết bị đã được thanh lý trước đó."
            );
        }

        // Không xóa bản ghi; chỉ chuyển trạng thái sang thanh lý.
        asset.Status = AssetStatus.Liquidated;
        asset.UpdatedAt = DateTime.UtcNow;

        // Lưu toàn bộ thay đổi xuống SQL Server.
        await _dbContext.SaveChangesAsync();

        return true;
    }

    // Kiểm tra ngày mua và ngày hết hạn bảo hành.
    private static void ValidateDates(
        DateTime? purchaseDate,
        DateTime? warrantyExpirationDate
    )
    {
        if (
            warrantyExpirationDate.HasValue &&
            !purchaseDate.HasValue
        )
        {
            throw new InvalidOperationException(
                "Phải nhập ngày mua khi có ngày hết hạn bảo hành."
            );
        }

        if (
            purchaseDate.HasValue &&
            warrantyExpirationDate.HasValue &&
            warrantyExpirationDate.Value.Date <=
            purchaseDate.Value.Date
        )
        {
            throw new InvalidOperationException(
                "Ngày hết hạn bảo hành phải sau ngày mua."
            );
        }
    }

    // Làm sạch chuỗi không bắt buộc; rỗng thì trả null.
    private static string? NormalizeOptionalValue(
        string? value,
        bool convertToUppercase = false
    )
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalizedValue = value.Trim();

        return convertToUppercase
            ? normalizedValue.ToUpperInvariant()
            : normalizedValue;
    }

    // Chuyển Entity tài sản thành Response DTO.
    private static AssetResponseDto MapToResponse(
        Asset asset
    )
    {
        return new AssetResponseDto
        {
            Id = asset.Id,
            AssetCode = asset.AssetCode,
            Name = asset.Name,
            SerialNumber = asset.SerialNumber,
            Brand = asset.Brand,
            Model = asset.Model,
            PurchaseDate = asset.PurchaseDate,
            PurchasePrice = asset.PurchasePrice,
            WarrantyExpirationDate =
                asset.WarrantyExpirationDate,
            StatusValue = (int)asset.Status,
            Status = asset.Status.ToString(),
            CategoryId = asset.CategoryId,
            CategoryCode = asset.Category.Code,
            CategoryName = asset.Category.Name,
            Description = asset.Description,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt
        };
    }
}