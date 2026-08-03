// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Handovers.
namespace AssetFlow.Api.DTOs.Handovers;

// Ghi chú: Request DTO nhận tình trạng và ghi chú khi trả tài sản.
public class ReturnAssetDto
{
    // Ghi chú: Chỉ chấp nhận giá trị thuộc enum được chỉ định.
    [EnumDataType(
        typeof(AssetCondition),
        ErrorMessage = "Tình trạng tài sản khi trả không hợp lệ."
    )]
    // Ghi chú: Tình trạng tài sản tại thời điểm trả.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetCondition ConditionAtReturn { get; set; } =
        AssetCondition.Good;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        500,
        ErrorMessage = "Ghi chú trả tài sản không được vượt quá 500 ký tự."
    )]
    // Ghi chú: Ghi chú riêng khi trả tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? ReturnNote { get; set; }
}
