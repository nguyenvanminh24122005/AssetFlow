using System.ComponentModel.DataAnnotations;

namespace AssetFlow.Api.DTOs.Handovers;

// Nhận dữ liệu khi lập phiếu bàn giao.
public class CreateAssetHandoverDto
{
    [Required(ErrorMessage = "Mã phiếu bàn giao là bắt buộc.")]
    [MaxLength(
        50,
        ErrorMessage = "Mã phiếu không được vượt quá 50 ký tự."
    )]
    // Mã phiếu bàn giao.
    public string HandoverCode { get; set; } = string.Empty;

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Nhân viên nhận tài sản không hợp lệ."
    )]
    // ID nhân viên nhận tài sản.
    public int EmployeeId { get; set; }

    // Ngày bàn giao.
    public DateTime HandoverDate { get; set; } =
        DateTime.UtcNow;

    [MaxLength(
        1000,
        ErrorMessage = "Ghi chú phiếu không được vượt quá 1000 ký tự."
    )]
    // Ghi chú chung của phiếu.
    public string? Note { get; set; }

    [MinLength(
        1,
        ErrorMessage = "Phiếu bàn giao phải có ít nhất một tài sản."
    )]
    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public List<CreateAssetHandoverItemDto> Items { get; set; } =
        new();
}