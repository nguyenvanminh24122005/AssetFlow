
using AssetFlow.Api.DTOs.Assets;
using AssetFlow.Api.Enums;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetFlow.Api.Controllers;

[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _assetService;

    public AssetsController(IAssetService assetService)
    {
        _assetService = assetService;
    }

    // Endpoint cũ vẫn được giữ lại để Dashboard và Phiếu bàn giao sử dụng.
    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? categoryId,
        [FromQuery] AssetStatus? status
    )
    {// ktr
        var assets = await _assetService.GetAllAsync(
            keyword,
            categoryId,
            status
        );

        return Ok(assets);//200+..
    }

    // Endpoint mới dành cho trang Quản lý tài sản có phân trang.
    [HttpGet("paged")]
    public async Task<ActionResult<PagedAssetResponseDto>> GetPaged(
        [FromQuery] AssetPaginationQueryDto query// nhạn
    )
    {
        var result = await _assetService.GetPagedAsync(// tr
            query.Keyword,
            query.CategoryId,
            query.Status,
            query.PageNumber,
            query.PageSize
        );

        return Ok(result);//200+ ...
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var asset = await _assetService.GetByIdAsync(id);// TK theo ID

        if (asset is null)
        {
            return NotFound(new
            {
                message = "Không tìm thấy thiết bị."// 404
            });
        }

        return Ok(asset);//200 +  
    }

    [HttpPost]
    public async Task<ActionResult> Create(
        [FromBody] CreateAssetDto request// n
    )
    {
        try
        {
            var asset = await _assetService.CreateAsync(request);//*

            return CreatedAtAction(
                nameof(GetById),
                new { id = asset.Id },
                asset
            );// 201+..
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new//409
            {
                message = exception.Message
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(
        int id,
        [FromBody] UpdateAssetDto request//n
    )
    {
        try// thực hiện 
        {
            var asset = await _assetService.UpdateAsync(
                id,
                request
            );

            if (asset is null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thiết bị."// 404
                });
            }

            return Ok(asset);//200 +  
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new// 409
            {
                message = exception.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Liquidate(int id)
    {
        try
        {
            var success = await _assetService.LiquidateAsync(id);// tr tltc
                                                                 // f  ktt

            if (!success)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thiết bị."//404
                });
            }

            return Ok(new//200
            {
                message =
                    "Thiết bị đã được chuyển sang trạng thái thanh lý."
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new//409
            {
                message = exception.Message
            });
        }
    }
}
