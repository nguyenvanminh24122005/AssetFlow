namespace AssetFlow.Api.Enums;

// Các trạng thái sử dụng của tài sản.
public enum AssetStatus
{
    Available = 1, // Sẵn sàng bàn giao
    PendingHandover = 2, // Đang chờ bàn giao
    InUse = 3, // Đang được sử dụng
    Maintenance = 4, // Đang bảo trì
    Damaged = 5, // Bị hư hỏng
    Lost = 6, // Bị thất lạc
    Liquidated = 7 // Đã thanh lý
}