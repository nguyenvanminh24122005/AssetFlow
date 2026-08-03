// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;
// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations.Schema để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations.Schema;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Entities.
namespace AssetFlow.Api.Entities;

// Ghi chú: Entity đại diện cho bảng tài sản trong database.
public class Asset
{
    // Ghi chú: ID dùng để xác định duy nhất một bản ghi.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int Id { get; set; }

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(50)]
    // Ghi chú: Mã tài sản, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string AssetCode { get; set; } = string.Empty;

    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(200)]
    // Ghi chú: Tên hiển thị của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string Name { get; set; } = string.Empty;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100)]
    // Ghi chú: Số serial của thiết bị; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? SerialNumber { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100)]
    // Ghi chú: Hãng sản xuất của tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Brand { get; set; }

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(100)]
    // Ghi chú: Tên model của tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Model { get; set; }

    // Ghi chú: Ngày mua tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? PurchaseDate { get; set; }

    // Ghi chú: Cấu hình kiểu cột tương ứng trong SQL Server.
    [Column(TypeName = "decimal(18,2)")]
    // Ghi chú: Giá mua tài sản.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public decimal? PurchasePrice { get; set; }

    // Ghi chú: Ngày hết hạn bảo hành.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? WarrantyExpirationDate { get; set; }

    // Ghi chú: Trạng thái hiện tại của dữ liệu.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetStatus Status { get; set; } = AssetStatus.Available;

    // Ghi chú: Khóa ngoại trỏ tới danh mục của tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int CategoryId { get; set; }

    // Ghi chú: Đối tượng danh mục liên quan của tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public AssetCategory Category { get; set; } = null!;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(1000)]
    // Ghi chú: Mô tả bổ sung; có thể để trống.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Description { get; set; }

    // Ghi chú: Thời điểm bản ghi được tạo.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Ghi chú: Thời điểm cập nhật gần nhất; có thể chưa có.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime? UpdatedAt { get; set; }
}
