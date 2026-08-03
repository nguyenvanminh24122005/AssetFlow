// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Entities.
namespace AssetFlow.Api.Entities;

// Ghi chú: Entity đại diện cho từng tài sản nằm trong một phiếu.
public class AssetHandoverItem
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Khóa ngoại trỏ tới phiếu bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int AssetHandoverId { get; set; }

    // Ghi chú: Đối tượng phiếu bàn giao liên quan.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetHandover AssetHandover { get; set; } = null!;

    // Ghi chú: Khóa ngoại trỏ tới tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int AssetId { get; set; }

    // Ghi chú: Thuộc tính Asset lưu một phần dữ liệu của đối tượng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public Asset Asset { get; set; } = null!;

    // Ghi chú: Tình trạng tài sản tại thời điểm bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetCondition ConditionAtHandover { get; set; } =
        AssetCondition.Good;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(500)]
    // Ghi chú: Ghi chú riêng của tài sản khi bàn giao.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? HandoverNote { get; set; }

    // Ghi chú: Thời điểm tài sản được trả; null nghĩa là chưa trả.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? ReturnedAt { get; set; }

    // Ghi chú: Tình trạng tài sản tại thời điểm trả.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetCondition? ConditionAtReturn { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(500)]
    // Ghi chú: Ghi chú riêng khi trả tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? ReturnNote { get; set; }
}
