// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Enums.
namespace AssetFlow.Api.Enums;

// Ghi chú: Enum quy định các trạng thái của phiếu bàn giao.
// Ghi chú: Enum giúp tránh dùng chuỗi trạng thái tùy ý và khó kiểm soát.
public enum HandoverStatus
{
    // Ghi chú: Draft = 1: Phiếu mới tạo và chưa xác nhận.
    Draft = 1,
    // Ghi chú: Completed = 2: Phiếu đã được xác nhận bàn giao.
    Completed = 2,
    // Ghi chú: PartiallyReturned = 3: Phiếu mới trả một phần tài sản.
    PartiallyReturned = 3,
    // Ghi chú: Returned = 4: Phiếu đã trả toàn bộ tài sản.
    Returned = 4,
    // Ghi chú: Cancelled = 5: Phiếu nháp đã bị hủy.
    Cancelled = 5
}
