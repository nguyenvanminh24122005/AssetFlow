using AssetFlow.Api.DTOs.Categories;

namespace AssetFlow.Api.Services.Interfaces;

// Interface khai báo các chức năng Service phải thực hiện.
public interface IAssetCategoryService
{
    // Lấy danh sách và áp dụng điều kiện tìm kiếm, lọc.
    Task<IReadOnlyList<AssetCategoryResponseDto>> GetAllAsync(
        string? keyword,
        bool? isActive
    );

    // Lấy dữ liệu theo từng trang.
    Task<PagedAssetCategoryResponseDto> GetPagedAsync(
        string? keyword,
        bool? isActive,
        int pageNumber,
        int pageSize
    );

    // Tìm một bản ghi theo ID.
    Task<AssetCategoryResponseDto?> GetByIdAsync(int id);

    // Kiểm tra và tạo bản ghi mới.
    Task<AssetCategoryResponseDto> CreateAsync(
        CreateAssetCategoryDto request
    );

    // Tìm, kiểm tra và cập nhật bản ghi.
    Task<AssetCategoryResponseDto?> UpdateAsync(
        int id,
        UpdateAssetCategoryDto request
    );

    // Ngừng hoạt động bản ghi, không xóa khỏi database.
    Task<bool> DeactivateAsync(int id);
}
