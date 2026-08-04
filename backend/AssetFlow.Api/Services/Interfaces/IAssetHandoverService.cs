using AssetFlow.Api.DTOs.Handovers;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.Services.Interfaces;

// Interface khai báo các chức năng Service phải thực hiện.
public interface IAssetHandoverService
{
    // Lấy danh sách và áp dụng điều kiện tìm kiếm, lọc.
    Task<IReadOnlyList<AssetHandoverResponseDto>> GetAllAsync(
        string? keyword,
        int? employeeId,
        HandoverStatus? status
    );


    // Lấy dữ liệu theo từng trang.
    Task<PagedAssetHandoverResponseDto> GetPagedAsync(
        string? keyword,
        int? employeeId,
        HandoverStatus? status,
        int pageNumber,
        int pageSize
    );

    // Tìm một bản ghi theo ID.
    Task<AssetHandoverResponseDto?> GetByIdAsync(int id);

    // Kiểm tra và tạo bản ghi mới.
    Task<AssetHandoverResponseDto> CreateAsync(
        CreateAssetHandoverDto request
    );

    // Xác nhận phiếu bàn giao.
    Task<AssetHandoverResponseDto?> ConfirmAsync(int id);

    // Trả một tài sản trong phiếu.
    Task<AssetHandoverResponseDto?> ReturnAssetAsync(
        int handoverId,
        int itemId,
        ReturnAssetDto request
    );

    // Hủy phiếu nháp.
    Task<AssetHandoverResponseDto?> CancelAsync(int id);
}