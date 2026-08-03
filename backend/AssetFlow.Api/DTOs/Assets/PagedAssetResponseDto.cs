namespace AssetFlow.Api.DTOs.Assets;

public sealed class PagedAssetResponseDto
{
    public IReadOnlyList<AssetResponseDto> Items { get; set; } =
        [];

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public int TotalAssets { get; set; }

    public int AvailableCount { get; set; }

    public int PendingHandoverCount { get; set; }

    public int MaintenanceCount { get; set; }

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;
}