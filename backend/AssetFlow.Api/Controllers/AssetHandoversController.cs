// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Handovers để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Handovers;
// Ghi chú: using nhập namespace AssetFlow.Api.Enums để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Enums;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.AspNetCore.Mvc để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Mvc;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Controllers.
namespace AssetFlow.Api.Controllers;

// Ghi chú: Đánh dấu đây là API Controller và bật validation tự động.
[ApiController]
// Ghi chú: Khai báo đường dẫn gốc của Controller.
[Route("api/asset-handovers")]
// Ghi chú: Controller nhận các yêu cầu HTTP về phiếu bàn giao.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetHandoversController : ControllerBase
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _handoverService chỉ được gán khi khởi tạo.
    // Ghi chú: _handoverService giữ đối tượng IAssetHandoverService để lớp sử dụng.
    private readonly IAssetHandoverService _handoverService;

    // Ghi chú: Constructor nhận Service phiếu bàn giao qua Dependency Injection.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetHandoversController(
        // Ghi chú: Tham số handoverService cung cấp dữ liệu đầu vào cho hàm.
        IAssetHandoverService handoverService
    )
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _handoverService = handoverService;
    }

    // Ghi chú: Endpoint GET dùng để đọc dữ liệu.
    [HttpGet]
    // Ghi chú: Lấy danh sách, đồng thời hỗ trợ tìm kiếm và lọc.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> GetAll(
        // Ghi chú: Từ khóa tìm kiếm; dấu ? nghĩa là có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] string? keyword,
        // Ghi chú: ID nhân viên dùng để lọc hoặc chọn người nhận.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] int? employeeId,
        // Ghi chú: Trạng thái dùng để lọc dữ liệu; có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] HandoverStatus? status
    )
    {
        // Ghi chú: Danh sách phiếu bàn giao được lấy từ database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var handovers = await _handoverService.GetAllAsync(
            keyword,
            employeeId,
            status
        );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(handovers);
    }


    // Ghi chú: Endpoint GET dùng để đọc dữ liệu.
    [HttpGet("paged")]
    // Ghi chú: Lấy danh sách theo từng trang và trả thêm thông tin phân trang.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<
        ActionResult<PagedAssetHandoverResponseDto>
    > GetPaged(
        // Ghi chú: Lấy giá trị từ query string trên URL.
        [FromQuery]
        // Ghi chú: Tham số query cung cấp dữ liệu đầu vào cho hàm.
        AssetHandoverPaginationQueryDto query
    )
    {
        // Ghi chú: Kết quả Service trả về cho Controller.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var result =
            await _handoverService.GetPagedAsync(
                query.Keyword,
                query.EmployeeId,
                query.Status,
                query.PageNumber,
                query.PageSize
            );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(result);
    }

    // Ghi chú: Endpoint GET dùng để đọc dữ liệu.
    [HttpGet("{id:int}")]
    // Ghi chú: Tìm một bản ghi theo ID.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> GetById(int id)
    {
        // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var handover =
            await _handoverService.GetByIdAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (handover is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
            return NotFound(new
            {
                message = "Không tìm thấy phiếu bàn giao."
            });
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(handover);
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost]
    // Ghi chú: Nhận DTO tạo mới, gọi Service xử lý và trả kết quả.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Create(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        [FromBody] CreateAssetHandoverDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var handover =
                await _handoverService.CreateAsync(request);

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: CreatedAtAction trả HTTP 201 và địa chỉ xem bản ghi vừa tạo.
            return CreatedAtAction(
                nameof(GetById),
                new { id = handover.Id },
                handover
            );
        }
        // Ghi chú: catch bắt lỗi được phát sinh trong try và trả thông báo phù hợp.
        catch (InvalidOperationException exception)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Conflict trả HTTP 409 khi có xung đột nghiệp vụ.
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost("{id:int}/confirm")]
    // Ghi chú: Xác nhận phiếu và chuyển tài sản sang đang sử dụng.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Confirm(int id)
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var handover =
                await _handoverService.ConfirmAsync(id);

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
            if (handover is null)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message = "Không tìm thấy phiếu bàn giao."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(handover);
        }
        // Ghi chú: catch bắt lỗi được phát sinh trong try và trả thông báo phù hợp.
        catch (InvalidOperationException exception)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Conflict trả HTTP 409 khi có xung đột nghiệp vụ.
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost("{handoverId:int}/items/{itemId:int}/return")]
    // Ghi chú: Trả một tài sản trong phiếu và cập nhật tình trạng khi trả.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> ReturnAsset(
        // Ghi chú: ID của phiếu bàn giao cần xử lý.
        int handoverId,
        // Ghi chú: ID của dòng tài sản trong phiếu.
        int itemId,
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        [FromBody] ReturnAssetDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var handover =
                await _handoverService.ReturnAssetAsync(
                    handoverId,
                    itemId,
                    request
                );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
            if (handover is null)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message = "Không tìm thấy phiếu bàn giao."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(handover);
        }
        // Ghi chú: catch bắt lỗi được phát sinh trong try và trả thông báo phù hợp.
        catch (InvalidOperationException exception)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Conflict trả HTTP 409 khi có xung đột nghiệp vụ.
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost("{id:int}/cancel")]
    // Ghi chú: Hủy phiếu nháp và giải phóng các tài sản đang giữ chỗ.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Cancel(int id)
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một phiếu bàn giao đang được xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var handover =
                await _handoverService.CancelAsync(id);

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
            if (handover is null)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message = "Không tìm thấy phiếu bàn giao."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(handover);
        }
        // Ghi chú: catch bắt lỗi được phát sinh trong try và trả thông báo phù hợp.
        catch (InvalidOperationException exception)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Conflict trả HTTP 409 khi có xung đột nghiệp vụ.
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }
}
