using AssetFlow.Api.DTOs.Assets;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.Services.Interfaces;

// Interface khai báo các chức năng Service phải thực hiện.
public interface IAssetService
{
    // Lấy danh sách và áp dụng điều kiện tìm kiếm, lọc.
    Task<IReadOnlyList<AssetResponseDto>> GetAllAsync(
        string? keyword,
        int? categoryId,
        AssetStatus? status
    );
    // Lấy dữ liệu theo từng trang.
    Task<PagedAssetResponseDto> GetPagedAsync(
        string? keyword,
        int? categoryId,
        AssetStatus? status,
        int pageNumber,
        int pageSize
    );
    // Tìm một bản ghi theo ID.
    Task<AssetResponseDto?> GetByIdAsync(int id);

    // Kiểm tra và tạo bản ghi mới.
    Task<AssetResponseDto> CreateAsync(
        CreateAssetDto request
    );

    // Tìm, kiểm tra và cập nhật bản ghi.
    Task<AssetResponseDto?> UpdateAsync(
        int id,
        UpdateAssetDto request
    );

    // Chuyển tài sản sang trạng thái thanh lý.
    Task<bool> LiquidateAsync(int id);
}