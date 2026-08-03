
// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Assets để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Assets;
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
[Route("api/assets")]
// Ghi chú: Controller nhận các yêu cầu HTTP về tài sản.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetsController : ControllerBase
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _assetService chỉ được gán khi khởi tạo.
    // Ghi chú: _assetService giữ đối tượng IAssetService để lớp sử dụng.
    private readonly IAssetService _assetService;

    // Ghi chú: Constructor nhận Service tài sản qua Dependency Injection.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetsController(IAssetService assetService)
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _assetService = assetService;
    }

    // Endpoint cũ vẫn được giữ lại để Dashboard và Phiếu bàn giao sử dụng.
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
        // Ghi chú: ID danh mục dùng để lọc hoặc liên kết tài sản.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] int? categoryId,
        // Ghi chú: Trạng thái dùng để lọc dữ liệu; có thể không truyền.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] AssetStatus? status
    )
    {
        // Ghi chú: Danh sách tài sản được lấy từ database.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var assets = await _assetService.GetAllAsync(
            keyword,
            categoryId,
            status
        );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(assets);
    }

    // Endpoint mới dành cho trang Quản lý tài sản có phân trang.
    // Ghi chú: Endpoint GET dùng để đọc dữ liệu.
    [HttpGet("paged")]
    // Ghi chú: Lấy danh sách theo từng trang và trả thêm thông tin phân trang.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult<PagedAssetResponseDto>> GetPaged(
        // Ghi chú: Tham số query cung cấp dữ liệu đầu vào cho hàm.
        [FromQuery] AssetPaginationQueryDto query
    )
    {
        // Ghi chú: Kết quả Service trả về cho Controller.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var result = await _assetService.GetPagedAsync(
            query.Keyword,
            query.CategoryId,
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
        // Ghi chú: Biến giữ một tài sản đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var asset = await _assetService.GetByIdAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (asset is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
            return NotFound(new
            {
                message = "Không tìm thấy thiết bị."
            });
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(asset);
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost]
    // Ghi chú: Nhận DTO tạo mới, gọi Service xử lý và trả kết quả.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Create(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        [FromBody] CreateAssetDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một tài sản đang được tìm hoặc xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var asset = await _assetService.CreateAsync(request);

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: CreatedAtAction trả HTTP 201 và địa chỉ xem bản ghi vừa tạo.
            return CreatedAtAction(
                nameof(GetById),
                new { id = asset.Id },
                asset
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

    // Ghi chú: Endpoint PUT dùng để cập nhật dữ liệu.
    [HttpPut("{id:int}")]
    // Ghi chú: Nhận ID cùng DTO mới, gọi Service cập nhật dữ liệu.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Update(
        // Ghi chú: ID của bản ghi cần tìm hoặc xử lý.
        int id,
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        [FromBody] UpdateAssetDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một tài sản đang được tìm hoặc xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var asset = await _assetService.UpdateAsync(
                id,
                request
            );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
            if (asset is null)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message = "Không tìm thấy thiết bị."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(asset);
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

    // Ghi chú: Endpoint DELETE của dự án dùng để đổi trạng thái, không xóa cứng.
    [HttpDelete("{id:int}")]
    // Ghi chú: Chuyển tài sản sang trạng thái đã thanh lý.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Liquidate(int id)
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Kết quả true hoặc false cho biết thao tác có thành công không.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
            var success = await _assetService.LiquidateAsync(id);

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
            if (!success)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message = "Không tìm thấy thiết bị."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(new
            {
                message =
                    "Thiết bị đã được chuyển sang trạng thái thanh lý."
            });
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
