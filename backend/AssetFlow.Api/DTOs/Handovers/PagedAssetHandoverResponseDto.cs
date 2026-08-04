namespace AssetFlow.Api.DTOs.Handovers;

// Chứa danh sách phiếu và thông tin phân trang.
public sealed class PagedAssetHandoverResponseDto
{
    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public IReadOnlyList<AssetHandoverResponseDto> Items { get; set; } =
        [];

    // Trang đang xem, mặc định là trang 1.
    public int PageNumber { get; set; }

    // Số bản ghi trong một trang.
    public int PageSize { get; set; }

    // Tổng số bản ghi phù hợp bộ lọc.
    public int TotalItems { get; set; }

    // Tổng số trang.
    public int TotalPages { get; set; }

    // Tổng số phiếu bàn giao.
    public int TotalHandovers { get; set; }

    // Số phiếu nháp.
    public int DraftCount { get; set; }

    // Số bản ghi đang hoạt động.
    public int ActiveCount { get; set; }

    // Số phiếu đã trả hết.
    public int ReturnedCount { get; set; }

    // Có trang trước khi trang hiện tại lớn hơn 1.
    public bool HasPreviousPage =>
        PageNumber > 1;

    // Có trang sau khi chưa tới trang cuối.
    public bool HasNextPage =>
        PageNumber < TotalPages;
}
