namespace AssetFlow.Api.DTOs.Employees;

public sealed class PagedEmployeeResponseDto
{
    public IReadOnlyList<EmployeeResponseDto> Items { get; set; } = [];

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public int TotalEmployees { get; set; }

    public int ActiveCount { get; set; }

    public int InactiveCount { get; set; }

    public int DepartmentCount { get; set; }

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}
