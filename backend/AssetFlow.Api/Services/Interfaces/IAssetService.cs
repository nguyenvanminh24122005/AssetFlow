// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Assets để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Assets;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Interfaces.
namespace AssetFlow.Api.Services.Interfaces;

// Ghi chú: Interface quy định các hàm Service tài sản phải có.
// Ghi chú: Interface chỉ khai báo hàm, không viết phần xử lý bên trong.
public interface IAssetService
{
    Task<IReadOnlyList<AssetResponseDto>> GetAllAsync(
        string? keyword,
        int? categoryId,
        AssetStatus? status
    );
    Task<PagedAssetResponseDto> GetPagedAsync(
        string? keyword,
        int? categoryId,
        AssetStatus? status,
        int pageNumber,
        int pageSize
    );
    Task<AssetResponseDto?> GetByIdAsync(int id);

    Task<AssetResponseDto> CreateAsync(
        CreateAssetDto request
    );

    Task<AssetResponseDto?> UpdateAsync(
        int id,
        UpdateAssetDto request
    );

    Task<bool> LiquidateAsync(int id);
}
