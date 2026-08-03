// Ghi chú: using nhập namespace System.ComponentModel.DataAnnotations để dùng các kiểu dữ liệu bên trong.
using System.ComponentModel.DataAnnotations;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.DTOs.Handovers.
namespace AssetFlow.Api.DTOs.Handovers;

// Ghi chú: Request DTO nhận đúng các trường Frontend gửi khi tạo mới.
public class CreateAssetHandoverDto
{
    // Ghi chú: Bắt buộc Frontend phải gửi giá trị cho trường này.
    [Required(ErrorMessage = "Mã phiếu bàn giao là bắt buộc.")]
    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        50,
        ErrorMessage = "Mã phiếu không được vượt quá 50 ký tự."
    )]
    // Ghi chú: Mã phiếu bàn giao, dùng để nhận biết và tránh trùng.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    // Ghi chú: string.Empty tạo giá trị chuỗi rỗng mặc định, tránh null.
    public string HandoverCode { get; set; } = string.Empty;

    // Ghi chú: Giới hạn giá trị trong khoảng hợp lệ.
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Nhân viên nhận tài sản không hợp lệ."
    )]
    // Ghi chú: Khóa ngoại trỏ tới nhân viên nhận tài sản.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public int EmployeeId { get; set; }

    // Ghi chú: Ngày thực hiện bàn giao.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public DateTime HandoverDate { get; set; } =
        DateTime.UtcNow;

    // Ghi chú: Giới hạn số ký tự tối đa của trường.
    [MaxLength(
        1000,
        ErrorMessage = "Ghi chú phiếu không được vượt quá 1000 ký tự."
    )]
    // Ghi chú: Ghi chú chung của phiếu.
    // Ghi chú: Dấu ? cho biết giá trị này được phép là null.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public string? Note { get; set; }

    // Ghi chú: Yêu cầu danh sách hoặc chuỗi có độ dài tối thiểu.
    [MinLength(
        1,
        ErrorMessage = "Phiếu bàn giao phải có ít nhất một tài sản."
    )]
    // Ghi chú: Danh sách dữ liệu của trang hoặc phiếu hiện tại.
    // Ghi chú: get dùng để đọc, set dùng để gán giá trị.
    public List<CreateAssetHandoverItemDto> Items { get; set; } =
        new();
}
