using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.Entities;

// Entity đại diện cho bảng phiếu bàn giao.
public class AssetHandover
{
    // Khóa chính của bản ghi.
    public int Id { get; set; }

    // Mã phiếu bàn giao.
    [Required]
    [MaxLength(50)]
    public string HandoverCode { get; set; } = string.Empty;

    // ID nhân viên nhận tài sản.
    public int EmployeeId { get; set; }

    // Dữ liệu Employee của đối tượng.
    public Employee Employee { get; set; } = null!;

    // Ngày bàn giao.
    public DateTime HandoverDate { get; set; }

    // Trạng thái hiện tại.
    public HandoverStatus Status { get; set; } =
        HandoverStatus.Draft;

    // Ghi chú chung của phiếu.
    [MaxLength(1000)]
    public string? Note { get; set; }

    // Thời điểm tạo bản ghi.
    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;

    // Thời điểm cập nhật gần nhất.
    public DateTime? UpdatedAt { get; set; }

    // Danh sách dữ liệu của trang hoặc danh sách chi tiết.
    public ICollection<AssetHandoverItem> Items { get; set; } =
        new List<AssetHandoverItem>();
}