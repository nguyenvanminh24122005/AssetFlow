// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Handovers để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Handovers;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Services.Interfaces.
namespace AssetFlow.Api.Services.Interfaces;

// Ghi chú: Interface quy định các hàm Service bàn giao phải có.
// Ghi chú: Interface chỉ khai báo hàm, không viết phần xử lý bên trong.
public interface IAssetHandoverService
{
    Task<IReadOnlyList<AssetHandoverResponseDto>> GetAllAsync(
        string? keyword,
        int? employeeId,
        HandoverStatus? status
    );


    Task<PagedAssetHandoverResponseDto> GetPagedAsync(
        string? keyword,
        int? employeeId,
        HandoverStatus? status,
        int pageNumber,
        int pageSize
    );

    Task<AssetHandoverResponseDto?> GetByIdAsync(int id);

    Task<AssetHandoverResponseDto> CreateAsync(
        CreateAssetHandoverDto request
    );

    Task<AssetHandoverResponseDto?> ConfirmAsync(int id);

    Task<AssetHandoverResponseDto?> ReturnAssetAsync(
        int handoverId,
        int itemId,
        ReturnAssetDto request
    );

    Task<AssetHandoverResponseDto?> CancelAsync(int id);
}
