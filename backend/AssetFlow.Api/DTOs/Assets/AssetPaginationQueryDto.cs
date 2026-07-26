using System.ComponentModel.DataAnnotations;
using AssetFlow.Api.Enums;

namespace AssetFlow.Api.DTOs.Assets;

public sealed class AssetPaginationQueryDto
{
    public string? Keyword { get; set; }

    public int? CategoryId { get; set; }

    public AssetStatus? Status { get; set; }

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