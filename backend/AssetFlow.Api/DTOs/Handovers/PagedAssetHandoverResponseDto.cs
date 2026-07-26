namespace AssetFlow.Api.DTOs.Handovers;

public sealed class PagedAssetHandoverResponseDto
{
    public IReadOnlyList<AssetHandoverResponseDto> Items { get; set; } =
        [];

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public int TotalHandovers { get; set; }

    public int DraftCount { get; set; }

    public int ActiveCount { get; set; }

    public int ReturnedCount { get; set; }

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;
}
