namespace AssetFlow.Api.DTOs.Handovers;

// Chứa thông tin phiếu bàn giao trả về Frontend.
public class AssetHandoverResponseDto
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã phiếu bàn giao.
    public string HandoverCode { get; set; } = string.Empty;

    // ID nhân viên nhận tài sản.
    public int EmployeeId { get; set; }

    // Mã nhân viên.
    public string EmployeeCode { get; set; } = string.Empty;

    // Tên nhân viên nhận tài sản.
    public string EmployeeName { get; set; } = string.Empty;

    // Phòng ban.
    public string? Department { get; set; }

    // Ngày bàn giao.
    public DateTime HandoverDate { get; set; }

    // Giá trị số của trạng thái.
    public int StatusValue { get; set; }

    // Trạng thái hiện tại.
    public string Status { get; set; } = string.Empty;

    // Ghi chú chung của phiếu.
    public string? Note { get; set; }

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; }

    // Thời điểm cập nhật gần nhất.
    public DateTime? UpdatedAt { get; set; }

    // Tổng số tài sản trong phiếu hoặc hệ thống.
    public int TotalAssets { get; set; }

    // Số tài sản đã trả trong phiếu.
    public int ReturnedAssets { get; set; }

    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public List<AssetHandoverItemResponseDto> Items { get; set; } =
        new();
}