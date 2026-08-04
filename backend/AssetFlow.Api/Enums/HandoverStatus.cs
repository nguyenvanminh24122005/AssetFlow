namespace AssetFlow.Api.Enums;

// Các trạng thái của phiếu bàn giao.
public enum HandoverStatus
{
    Draft = 1, // Phiếu nháp
    Completed = 2, // Đã xác nhận bàn giao
    PartiallyReturned = 3, // Đã trả một phần
    Returned = 4, // Đã trả toàn bộ
    Cancelled = 5 // Đã hủy
}