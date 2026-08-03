// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Enums.
namespace AssetFlow.Api.Enums;

// Ghi chú: Enum quy định các mức tình trạng của tài sản.
// Ghi chú: Enum giúp tránh dùng chuỗi trạng thái tùy ý và khó kiểm soát.
public enum AssetCondition
{
    // Ghi chú: New = 1: Tài sản mới.
    New = 1,
    // Ghi chú: Good = 2: Tài sản còn tốt.
    Good = 2,
    // Ghi chú: Fair = 3: Tài sản đã qua sử dụng nhưng vẫn dùng được.
    Fair = 3,
    // Ghi chú: Damaged = 4: Tài sản bị hỏng.
    Damaged = 4
}
