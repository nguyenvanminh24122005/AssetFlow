namespace AssetFlow.Api.DTOs.Assets;

// Chứa danh sách tài sản và thông tin phân trang.
public sealed class PagedAssetResponseDto
{
    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public IReadOnlyList<AssetResponseDto> Items { get; set; } =
        [];

    // Trang đang xem, mặc định là trang 1.
    public int PageNumber { get; set; }

    // Số bản ghi trong một trang.
    public int PageSize { get; set; }

    // Tổng số bản ghi phù hợp bộ lọc.
    public int TotalItems { get; set; }

    // Tổng số trang.
    public int TotalPages { get; set; }

    // Tổng số tài sản trong phiếu hoặc hệ thống.
    public int TotalAssets { get; set; }

    // Số tài sản đang sẵn sàng.
    public int AvailableCount { get; set; }

    // Số tài sản đang chờ bàn giao.
    public int PendingHandoverCount { get; set; }

    // Số tài sản đang bảo trì.
    public int MaintenanceCount { get; set; }

    // Có trang trước khi trang hiện tại lớn hơn 1.
    public bool HasPreviousPage =>
        PageNumber > 1;

    // Có trang sau khi chưa tới trang cuối.
    public bool HasNextPage =>
        PageNumber < TotalPages;
}