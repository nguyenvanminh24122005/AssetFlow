using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.DTOs.Handovers;

public sealed class AssetHandoverPaginationQueryDto
{
    public string? Keyword { get; set; }

    public int? EmployeeId { get; set; }

    public HandoverStatus? Status { get; set; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Số trang phải lớn hơn hoặc bằng 1."
    )]
    public int PageNumber { get; set; } = 1;

    [Range(
        1,
        100,
        ErrorMessage = "Kích thước trang phải từ 1 đến 100."
    )]
    public int PageSize { get; set; } = 10;
}
