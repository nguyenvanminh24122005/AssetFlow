// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Handovers.
namespace AssetFlow.Api.DTOs.Handovers;

// Ghi chú: Request DTO nhận đúng các trường Frontend gửi khi tạo mới.
public class CreateAssetHandoverItemDto
{
    // Ghi chú: Giới hạn giá trị trong khoảng hợp lệ.
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Tài sản được chọn không hợp lệ."
    )]
    // Ghi chú: Khóa ngoại trỏ tới tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int AssetId { get; set; }

    // Ghi chú: Chỉ chấp nhận giá trị thuộc enum được chỉ định.
    [EnumDataType(
        typeof(AssetCondition),
        ErrorMessage = "Tình trạng tài sản khi bàn giao không hợp lệ."
    )]
    // Ghi chú: Tình trạng tài sản tại thời điểm bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetCondition ConditionAtHandover { get; set; } =
        AssetCondition.Good;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        500,
        ErrorMessage = "Ghi chú tài sản không được vượt quá 500 ký tự."
    )]
    // Ghi chú: Ghi chú riêng của tài sản khi bàn giao.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? HandoverNote { get; set; }
}
