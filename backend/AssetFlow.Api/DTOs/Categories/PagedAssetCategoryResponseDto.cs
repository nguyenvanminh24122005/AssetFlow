// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Categories.
namespace AssetFlow.Api.DTOs.Categories;

// Ghi chú: Response DTO gói danh sách, phân trang và số liệu thống kê.
// Ghi chú: sealed nghĩa là không cho lớp khác kế thừa lớp này.
public sealed class PagedAssetCategoryResponseDto
{
    // Ghi chú: Danh sách dữ liệu của trang hoặc phiếu hiện tại.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public IReadOnlyList<AssetCategoryResponseDto> Items { get; set; } =
        [];

    // Ghi chú: Số thứ tự của trang đang xem.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int PageNumber { get; set; }

    // Ghi chú: Số bản ghi tối đa trên một trang.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int PageSize { get; set; }

    // Ghi chú: Tổng số bản ghi sau khi áp dụng bộ lọc.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int TotalItems { get; set; }

    // Ghi chú: Tổng số trang được tính từ TotalItems và PageSize.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int TotalPages { get; set; }

    // Ghi chú: Tổng số danh mục trong hệ thống.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int TotalCategories { get; set; }

    // Ghi chú: Số bản ghi đang hoạt động hoặc đang xử lý.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int ActiveCount { get; set; }

    // Ghi chú: Số bản ghi đã ngừng hoạt động.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int InactiveCount { get; set; }

    // Ghi chú: Số danh mục đang có ít nhất một tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int CategoriesWithAssetsCount { get; set; }

    // Ghi chú: Cho biết có thể quay về trang trước hay không.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public bool HasPreviousPage =>
        PageNumber > 1;

    // Ghi chú: Cho biết có thể chuyển sang trang sau hay không.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public bool HasNextPage =>
        PageNumber < TotalPages;
}
