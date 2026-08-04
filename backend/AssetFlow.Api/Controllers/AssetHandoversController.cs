using AssetFlow.Api.DTOs.Handovers;
using AssetFlow.Api.Enums;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetFlow.Api.Controllers;

[ApiController]
[Route("api/asset-handovers")]
public class AssetHandoversController : ControllerBase
{
    private readonly IAssetHandoverService _handoverService;

    public AssetHandoversController(
        IAssetHandoverService handoverService
    )
    {
        _handoverService = handoverService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? employeeId,
        [FromQuery] HandoverStatus? status
    )
    {
        var handovers = await _handoverService.GetAllAsync(
            keyword,
            employeeId,
            status
        );

        return Ok(handovers);//200 +
    }


    [HttpGet("paged")]
    public async Task<
        ActionResult<PagedAssetHandoverResponseDto>
    > GetPaged(
        [FromQuery]
        AssetHandoverPaginationQueryDto query// DL nhan vao chưa bduoi
    )
    {// tinh tt...
        var result =
            await _handoverService.GetPagedAsync(
                query.Keyword,
                query.EmployeeId,
                query.Status,
                query.PageNumber,
                query.PageSize
            );

        return Ok(result);// 200+...
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var handover =
            await _handoverService.GetByIdAsync(id);

        if (handover is null)
        {
            return NotFound(new
            {
                message = "Không tìm thấy phiếu bàn giao."//404
            });
        }

        return Ok(handover);//200 + ...
    }

    [HttpPost]
    public async Task<ActionResult> Create(
        [FromBody] CreateAssetHandoverDto request//nhan
    )
    {
        try
        {// kiểm tra all
            var handover =
                await _handoverService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = handover.Id },
                handover
            );//201 + ..
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });//409 tr
        }
    }

    [HttpPost("{id:int}/confirm")]
    public async Task<ActionResult> Confirm(int id)
    {
        try
        {
            var handover =// kiểm tra
                await _handoverService.ConfirmAsync(id);

            if (handover is null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phiếu bàn giao."// 404
                });
            }

            return Ok(handover);//200
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new// 409 XN/huy
            {
                message = exception.Message
            });
        }
    }

    [HttpPost("{handoverId:int}/items/{itemId:int}/return")]
    public async Task<ActionResult> ReturnAsset(
        int handoverId,
        int itemId,
        [FromBody] ReturnAssetDto request
    )
    {
        try
        {
            var handover =// ktr
                await _handoverService.ReturnAssetAsync(
                    handoverId,
                    itemId,
                    request
                );

            if (handover is null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phiếu bàn giao."// 404
                });
            }

            return Ok(handover);//200
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new//409
            {
                message = exception.Message
            });
        }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult> Cancel(int id)
    {
        try
        {
            var handover =//ktr
                await _handoverService.CancelAsync(id);

            if (handover is null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phiếu bàn giao."//404
                });
            }

            return Ok(handover);//200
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