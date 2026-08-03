// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Enums.
namespace AssetFlow.Api.Enums;

// Ghi chú: Enum quy định các trạng thái sử dụng của tài sản.
// Ghi chú: Enum giúp tránh dùng chuỗi trạng thái tùy ý và khó kiểm soát.
public enum AssetStatus
{
    // Ghi chú: Available = 1: Tài sản đang sẵn sàng để bàn giao.
    Available = 1,
    // Ghi chú: PendingHandover = 2: Tài sản đang được giữ chỗ trong phiếu nháp.
    PendingHandover = 2,
    // Ghi chú: InUse = 3: Tài sản đã bàn giao và đang được sử dụng.
    InUse = 3,
    // Ghi chú: Maintenance = 4: Tài sản đang được bảo trì.
    Maintenance = 4,
    // Ghi chú: Damaged = 5: Tài sản bị hỏng.
    Damaged = 5,
    // Ghi chú: Lost = 6: Tài sản đã bị thất lạc.
    Lost = 6,
    // Ghi chú: Liquidated = 7: Tài sản đã được thanh lý.
    Liquidated = 7
}
