// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Handovers.
namespace AssetFlow.Api.DTOs.Handovers;

// Ghi chú: Response DTO chứa các trường Backend trả về cho Frontend.
public class AssetHandoverResponseDto
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Mã phiếu bàn giao, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string HandoverCode { get; set; } = string.Empty;

    // Ghi chú: Khóa ngoại trỏ tới nhân viên nhận tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int EmployeeId { get; set; }

    // Ghi chú: Mã nhân viên, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string EmployeeCode { get; set; } = string.Empty;

    // Ghi chú: Tên nhân viên nhận tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string EmployeeName { get; set; } = string.Empty;

    // Ghi chú: Phòng ban của nhân viên.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Department { get; set; }

    // Ghi chú: Ngày thực hiện bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime HandoverDate { get; set; }

    // Ghi chú: Giá trị số của enum trạng thái để Frontend dễ sử dụng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int StatusValue { get; set; }

    // Ghi chú: Trạng thái hiện tại của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Status { get; set; } = string.Empty;

    // Ghi chú: Ghi chú chung của phiếu.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Note { get; set; }

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; }

    // Ghi chú: Thời điểm cập nhật gần nhất; có thể chưa có.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? UpdatedAt { get; set; }

    // Ghi chú: Tổng số tài sản trong hệ thống hoặc trong phiếu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int TotalAssets { get; set; }

    // Ghi chú: Số tài sản trong phiếu đã được trả.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int ReturnedAssets { get; set; }

    // Ghi chú: Danh sách dữ liệu của trang hoặc phiếu hiện tại.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public List<AssetHandoverItemResponseDto> Items { get; set; } =
        new();
}
