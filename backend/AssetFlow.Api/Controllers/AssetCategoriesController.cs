// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Categories để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Categories;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.AspNetCore.Mvc để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Mvc;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Controllers.
namespace AssetFlow.Api.Controllers;

// Ghi chú: Đánh dấu đây là API Controller và bật validation tự động.
[ApiController]
// Ghi chú: Khai báo đường dẫn gốc của Controller.
[Route("api/asset-categories")]
// Ghi chú: Controller nhận các yêu cầu HTTP về danh mục tài sản.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class AssetCategoriesController : ControllerBase
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _categoryService chỉ được gán khi khởi tạo.
    // Ghi chú: _categoryService giữ đối tượng IAssetCategoryService để lớp sử dụng.
    private readonly IAssetCategoryService _categoryService;

    // Ghi chú: Constructor nhận Service danh mục tài sản qua Dependency Injection.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public AssetCategoriesController(
        // Ghi chú: Tham số categoryService cung cấp dữ liệu đầu vào cho hàm.
        IAssetCategoryService categoryService
    )
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _categoryService = categoryService;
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
        // Ghi chú: Bộ lọc trạng thái hoạt động; null nghĩa là không lọc.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] bool? isActive
    )
    {
        // Ghi chú: Danh sách danh mục Service trả về.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var categories =
            await _categoryService.GetAllAsync(
                keyword,
                isActive
            );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(categories);
    }

    // Ghi chú: Endpoint GET dùng để đọc dữ liệu.
    [HttpGet("paged")]
    // Ghi chú: Lấy danh sách theo từng trang và trả thêm thông tin phân trang.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<
        ActionResult<PagedAssetCategoryResponseDto>
    > GetPaged(
        // Ghi chú: Lấy giá trị từ query string trên URL.
        [FromQuery]
        // Ghi chú: Tham số query cung cấp dữ liệu đầu vào cho hàm.
        AssetCategoryPaginationQueryDto query
    )
    {
        // Ghi chú: Kết quả Service trả về cho Controller.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var result =
            await _categoryService.GetPagedAsync(
                query.Keyword,
                query.IsActive,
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
        // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var category =
            await _categoryService.GetByIdAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (category is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
            return NotFound(new
            {
                message =
                    "Không tìm thấy danh mục tài sản."
            });
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(category);
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost]
    // Ghi chú: Nhận DTO tạo mới, gọi Service xử lý và trả kết quả.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Create(
        // Ghi chú: Lấy JSON trong body và ánh xạ vào DTO.
        [FromBody]
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        CreateAssetCategoryDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var category =
                await _categoryService.CreateAsync(
                    request
                );

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: CreatedAtAction trả HTTP 201 và địa chỉ xem bản ghi vừa tạo.
            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                category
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
        // Ghi chú: Lấy JSON trong body và ánh xạ vào DTO.
        [FromBody]
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        UpdateAssetCategoryDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một danh mục đang được tìm hoặc xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var category =
                await _categoryService.UpdateAsync(
                    id,
                    request
                );

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
            if (category is null)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message =
                        "Không tìm thấy danh mục tài sản."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(category);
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
    // Ghi chú: Ngừng hoạt động bản ghi thay vì xóa khỏi database.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Deactivate(int id)
    {
        // Ghi chú: Kết quả true hoặc false cho biết thao tác có thành công không.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var success =
            await _categoryService.DeactivateAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!success)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
            return NotFound(new
            {
                message =
                    "Không tìm thấy danh mục tài sản."
            });
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(new
        {
            message =
                "Đã ngừng hoạt động danh mục tài sản."
        });
    }
}
