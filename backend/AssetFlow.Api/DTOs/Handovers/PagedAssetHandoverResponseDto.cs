// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Handovers.
namespace AssetFlow.Api.DTOs.Handovers;

// Ghi chú: Response DTO gói danh sách, phân trang và số liệu thống kê.
// Ghi chú: sealed nghĩa là không cho lớp khác kế thừa lớp này.
public sealed class PagedAssetHandoverResponseDto
{
    // Ghi chú: Danh sách dữ liệu của trang hoặc phiếu hiện tại.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public IReadOnlyList<AssetHandoverResponseDto> Items { get; set; } =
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

    // Ghi chú: Tổng số phiếu trong hệ thống.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int TotalHandovers { get; set; }

    // Ghi chú: Số phiếu đang ở trạng thái nháp.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int DraftCount { get; set; }

    // Ghi chú: Số bản ghi đang hoạt động hoặc đang xử lý.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int ActiveCount { get; set; }

    // Ghi chú: Số phiếu đã trả hết tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int ReturnedCount { get; set; }

    // Ghi chú: Cho biết có thể quay về trang trước hay không.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public bool HasPreviousPage =>
        PageNumber > 1;

    // Ghi chú: Cho biết có thể chuyển sang trang sau hay không.
    // Ghi chú: => là thuộc tính tính toán, giá trị được tính mỗi lần đọc.
    public bool HasNextPage =>
        PageNumber < TotalPages;
}
