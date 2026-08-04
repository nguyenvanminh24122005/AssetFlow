using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.DTOs.Handovers;

// Nhận tình trạng và ghi chú khi trả tài sản.
public class ReturnAssetDto
{
    [EnumDataType(
        typeof(AssetCondition),
        ErrorMessage = "Tình trạng tài sản khi trả không hợp lệ."
    )]
    // Tình trạng tài sản lúc trả.
    public AssetCondition ConditionAtReturn { get; set; } =
        AssetCondition.Good;

    [MaxLength(
        500,
        ErrorMessage = "Ghi chú trả tài sản không được vượt quá 500 ký tự."
    )]
    // Ghi chú lúc trả.
    public string? ReturnNote { get; set; }
}