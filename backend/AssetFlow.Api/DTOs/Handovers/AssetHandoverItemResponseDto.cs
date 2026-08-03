// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Handovers.
namespace AssetFlow.Api.DTOs.Handovers;

// Ghi chú: Response DTO chứa các trường Backend trả về cho Frontend.
public class AssetHandoverItemResponseDto
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Khóa ngoại trỏ tới tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int AssetId { get; set; }

    // Ghi chú: Mã tài sản, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string AssetCode { get; set; } = string.Empty;

    // Ghi chú: Tên tài sản trả về cho Frontend.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string AssetName { get; set; } = string.Empty;

    // Ghi chú: Số serial của thiết bị; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? SerialNumber { get; set; }

    // Ghi chú: Giá trị số của tình trạng khi bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int ConditionAtHandoverValue { get; set; }

    // Ghi chú: Tình trạng tài sản tại thời điểm bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string ConditionAtHandover { get; set; } =
        string.Empty;

    // Ghi chú: Ghi chú riêng của tài sản khi bàn giao.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? HandoverNote { get; set; }

    // Ghi chú: Thời điểm tài sản được trả; null nghĩa là chưa trả.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? ReturnedAt { get; set; }

    // Ghi chú: Giá trị số của tình trạng khi trả.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int? ConditionAtReturnValue { get; set; }

    // Ghi chú: Tình trạng tài sản tại thời điểm trả.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? ConditionAtReturn { get; set; }

    // Ghi chú: Ghi chú riêng khi trả tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? ReturnNote { get; set; }

    // Ghi chú: Cho biết tài sản trong phiếu đã được trả hay chưa.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public bool IsReturned { get; set; }
}
