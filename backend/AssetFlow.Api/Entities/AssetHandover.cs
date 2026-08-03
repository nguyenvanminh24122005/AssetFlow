// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Entities.
namespace AssetFlow.Api.Entities;

// Ghi chú: Entity đại diện cho bảng phiếu bàn giao.
public class AssetHandover
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(50)]
    // Ghi chú: Mã phiếu bàn giao, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string HandoverCode { get; set; } = string.Empty;

    // Ghi chú: Khóa ngoại trỏ tới nhân viên nhận tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int EmployeeId { get; set; }

    // Ghi chú: Đối tượng nhân viên liên quan tới phiếu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public Employee Employee { get; set; } = null!;

    // Ghi chú: Ngày thực hiện bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime HandoverDate { get; set; }

    // Ghi chú: Trạng thái hiện tại của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public HandoverStatus Status { get; set; } =
        HandoverStatus.Draft;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(1000)]
    // Ghi chú: Ghi chú chung của phiếu.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Note { get; set; }

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;

    // Ghi chú: Thời điểm cập nhật gần nhất; có thể chưa có.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? UpdatedAt { get; set; }

    // Ghi chú: Danh sách dữ liệu của trang hoặc phiếu hiện tại.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public ICollection<AssetHandoverItem> Items { get; set; } =
        new List<AssetHandoverItem>();
}
