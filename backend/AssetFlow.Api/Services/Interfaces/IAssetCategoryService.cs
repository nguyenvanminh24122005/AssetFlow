// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Categories để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Categories;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Interfaces.
namespace AssetFlow.Api.Services.Interfaces;

// Ghi chú: Interface quy định các hàm Service danh mục phải có.
// Ghi chú: Interface chỉ khai báo hàm, không viết phần xử lý bên trong.
public interface IAssetCategoryService
{
    Task<IReadOnlyList<AssetCategoryResponseDto>> GetAllAsync(
        string? keyword,
        bool? isActive
    );

    Task<PagedAssetCategoryResponseDto> GetPagedAsync(
        string? keyword,
        bool? isActive,
        int pageNumber,
        int pageSize
    );

    Task<AssetCategoryResponseDto?> GetByIdAsync(int id);

    Task<AssetCategoryResponseDto> CreateAsync(
        CreateAssetCategoryDto request
    );

    Task<AssetCategoryResponseDto?> UpdateAsync(
        int id,
        UpdateAssetCategoryDto request
    );

    Task<bool> DeactivateAsync(int id);
}
