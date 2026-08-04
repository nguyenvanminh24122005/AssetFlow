using AssetFlow.Api.DTOs.Categories;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetFlow.Api.Controllers;

[ApiController]
[Route("api/asset-categories")]
public class AssetCategoriesController : ControllerBase
{
    private readonly IAssetCategoryService _categoryService;

    public AssetCategoriesController(
        IAssetCategoryService categoryService
    )
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? keyword,//N
        [FromQuery] bool? isActive
    )
    {
        var categories =
            await _categoryService.GetAllAsync(
                keyword,
                isActive
            );

        return Ok(categories);// 200 ok
    }

    [HttpGet("paged")]
    public async Task<
        ActionResult<PagedAssetCategoryResponseDto>
    > GetPaged(
        [FromQuery]
        AssetCategoryPaginationQueryDto query// dữ liệu nhận 
    )// controller sẽ lấy từng giá trị trong DTo chuyển cho service 
    {
        var result =
            await _categoryService.GetPagedAsync(  //lc, tính tst..
                query.Keyword,
                query.IsActive,
                query.PageNumber,
                query.PageSize
            );

        return Ok(result);//trht, tst...
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {// Contr YC SV t ID T:U
        var category =
            await _categoryService.GetByIdAsync(id);

        if (category is null)
        {
            return NotFound(new
            {
                message =
                    "Không tìm thấy danh mục tài sản."//404 
            });
        }

        return Ok(category);// 200 ok + tt
    }

    [HttpPost]
    public async Task<ActionResult> Create(
        [FromBody]// DL là RQ
        CreateAssetCategoryDto request// nhận từ 
    )
    {
        try
        {
            var category =
                await _categoryService.CreateAsync(
                    request
                );

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                category
            );// 201 +...
        }
        catch (InvalidOperationException exception)//409 tr
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(
        int id,
        [FromBody]
        UpdateAssetCategoryDto request
    )
    {
        try// SV XL
        {
            var category =
                await _categoryService.UpdateAsync(
                    id,//*
                    request
                );// CN L,DTB

            if (category is null)
            {
                return NotFound(new
                {
                    message =
                        "Không tìm thấy danh mục tài sản."//404 
                });
            }

            return Ok(category);//200 + ..
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message//409 tr
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Deactivate(int id)
    {//tr tc
     //f  ktt
        var success =
            await _categoryService.DeactivateAsync(id);

        if (!success)//*!
        {
            return NotFound(new
            {
                message =
                    "Không tìm thấy danh mục tài sản."//404
            });
        }

        return Ok(new//200 +...
        {
            message =
                "Đã ngừng hoạt động danh mục tài sản."
        });
    }
}
