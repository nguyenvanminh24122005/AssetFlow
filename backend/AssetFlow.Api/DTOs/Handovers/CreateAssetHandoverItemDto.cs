using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.DTOs.Handovers;

// Nhận thông tin một tài sản được chọn vào phiếu.
public class CreateAssetHandoverItemDto
{
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Tài sản được chọn không hợp lệ."
    )]
    // ID tài sản.
    public int AssetId { get; set; }

    [EnumDataType(
        typeof(AssetCondition),
        ErrorMessage = "Tình trạng tài sản khi bàn giao không hợp lệ."
    )]
    // Tình trạng tài sản lúc bàn giao.
    public AssetCondition ConditionAtHandover { get; set; } =
        AssetCondition.Good;

    [MaxLength(
        500,
        ErrorMessage = "Ghi chú tài sản không được vượt quá 500 ký tự."
    )]
    // Ghi chú lúc bàn giao.
    public string? HandoverNote { get; set; }
}