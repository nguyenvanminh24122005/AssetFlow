namespace AssetFlow.Api.DTOs.Categories;

public sealed class PagedAssetCategoryResponseDto
{
    public IReadOnlyList<AssetCategoryResponseDto> Items { get; set; } =
        [];

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public int TotalCategories { get; set; }

    public int ActiveCount { get; set; }

    public int InactiveCount { get; set; }

    public int CategoriesWithAssetsCount { get; set; }

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;
}
