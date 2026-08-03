// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Entities.
namespace AssetFlow.Api.Entities;

// Ghi chú: Entity đại diện cho bảng danh mục tài sản.
public class AssetCategory
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(30)]
    // Ghi chú: Mã ngắn dùng để nhận biết danh mục.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Code { get; set; } = string.Empty;

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100)]
    // Ghi chú: Tên hiển thị của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Name { get; set; } = string.Empty;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(500)]
    // Ghi chú: Mô tả bổ sung; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Description { get; set; }

    // Ghi chú: Cho biết bản ghi còn hoạt động hay đã ngừng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: Phần sau dấu = là giá trị mặc định khi Frontend không truyền.
    public bool IsActive { get; set; } = true;

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Ghi chú: Thuộc tính Assets lưu một phần dữ liệu của đối tượng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
