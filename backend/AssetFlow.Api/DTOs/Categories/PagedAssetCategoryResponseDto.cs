namespace AssetFlow.Api.DTOs.Categories;

// Chứa danh sách danh mục và thông tin phân trang.
public sealed class PagedAssetCategoryResponseDto
{
    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public IReadOnlyList<AssetCategoryResponseDto> Items { get; set; } =
        [];

    // Trang đang xem, mặc định là trang 1.
    public int PageNumber { get; set; }

    // Số bản ghi trong một trang.
    public int PageSize { get; set; }

    // Tổng số bản ghi phù hợp bộ lọc.
    public int TotalItems { get; set; }

    // Tổng số trang.
    public int TotalPages { get; set; }

    // Tổng số danh mục.
    public int TotalCategories { get; set; }

    // Số bản ghi đang hoạt động.
    public int ActiveCount { get; set; }

    // Số bản ghi đã ngừng hoạt động.
    public int InactiveCount { get; set; }

    // Số danh mục đang có tài sản.
    public int CategoriesWithAssetsCount { get; set; }

    // Có trang trước khi trang hiện tại lớn hơn 1.
    public bool HasPreviousPage =>
        PageNumber > 1;

    // Có trang sau khi chưa tới trang cuối.
    public bool HasNextPage =>
        PageNumber < TotalPages;
}
