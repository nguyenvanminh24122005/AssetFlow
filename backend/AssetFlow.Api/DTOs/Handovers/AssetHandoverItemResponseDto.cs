namespace AssetFlow.Api.DTOs.Handovers;

// Chứa thông tin một tài sản trong phiếu bàn giao.
public class AssetHandoverItemResponseDto
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // ID tài sản.
    public int AssetId { get; set; }

    // Mã tài sản.
    public string AssetCode { get; set; } = string.Empty;

    // Tên tài sản.
    public string AssetName { get; set; } = string.Empty;

    // Số serial của thiết bị.
    public string? SerialNumber { get; set; }

    // Giá trị số của tình trạng lúc giao.
    public int ConditionAtHandoverValue { get; set; }

    // Tình trạng tài sản lúc bàn giao.
    public string ConditionAtHandover { get; set; } =
        string.Empty;

    // Ghi chú lúc bàn giao.
    public string? HandoverNote { get; set; }

    // Thời điểm tài sản được trả.
    public DateTime? ReturnedAt { get; set; }

    // Giá trị số của tình trạng lúc trả.
    public int? ConditionAtReturnValue { get; set; }

    // Tình trạng tài sản lúc trả.
    public string? ConditionAtReturn { get; set; }

    // Ghi chú lúc trả.
    public string? ReturnNote { get; set; }

    // Cho biết tài sản đã được trả hay chưa.
    public bool IsReturned { get; set; }
}