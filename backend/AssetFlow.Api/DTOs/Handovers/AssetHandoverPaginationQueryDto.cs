using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.DTOs.Handovers;

// Nhận điều kiện tìm kiếm, lọc và phân trang phiếu.
public sealed class AssetHandoverPaginationQueryDto
{
    // Từ khóa dùng để tìm kiếm.
    public string? Keyword { get; set; }

    // ID nhân viên nhận tài sản.
    public int? EmployeeId { get; set; }

    // Trạng thái hiện tại.
    public HandoverStatus? Status { get; set; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Số trang phải lớn hơn hoặc bằng 1."
    )]
    // Trang đang xem, mặc định là trang 1.
    public int PageNumber { get; set; } = 1;

    [Range(
        1,
        100,
        ErrorMessage = "Kích thước trang phải từ 1 đến 100."
    )]
    // Số bản ghi trong một trang.
    public int PageSize { get; set; } = 10;
}
