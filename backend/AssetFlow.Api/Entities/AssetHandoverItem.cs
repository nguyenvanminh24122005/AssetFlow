using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.Entities;

// Entity lưu từng tài sản nằm trong một phiếu bàn giao.
public class AssetHandoverItem
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Khóa ngoại trỏ tới phiếu bàn giao.
    public int AssetHandoverId { get; set; }

    // Đối tượng phiếu liên quan.
    public AssetHandover AssetHandover { get; set; } = null!;

    // ID tài sản.
    public int AssetId { get; set; }

    // Đối tượng tài sản liên quan.
    public Asset Asset { get; set; } = null!;

    // Tình trạng tài sản lúc bàn giao.
    public AssetCondition ConditionAtHandover { get; set; } =
        AssetCondition.Good;

    // Ghi chú lúc bàn giao.
    [MaxLength(500)]
    public string? HandoverNote { get; set; }

    // Thời điểm tài sản được trả.
    public DateTime? ReturnedAt { get; set; }

    // Tình trạng tài sản lúc trả.
    public AssetCondition? ConditionAtReturn { get; set; }

    // Ghi chú lúc trả.
    [MaxLength(500)]
    public string? ReturnNote { get; set; }
}