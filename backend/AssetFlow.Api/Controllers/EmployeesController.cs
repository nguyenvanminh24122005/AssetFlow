// Ghi chú: using nhập namespace AssetFlow.Api.DTOs.Employees để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.DTOs.Employees;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.AspNetCore.Mvc để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Mvc;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Controllers.
namespace AssetFlow.Api.Controllers;

// Ghi chú: Đánh dấu đây là API Controller và bật validation tự động.
[ApiController]
// Ghi chú: Khai báo đường dẫn gốc của Controller.
[Route("api/employees")]
// Ghi chú: Controller nhận các yêu cầu HTTP về nhân viên.
// Ghi chú: Dấu : cho biết lớp kế thừa lớp cha hoặc thực hiện Interface.
public class EmployeesController : ControllerBase
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _employeeService chỉ được gán khi khởi tạo.
    // Ghi chú: _employeeService giữ đối tượng IEmployeeService để lớp sử dụng.
    private readonly IEmployeeService _employeeService;

    // Ghi chú: Constructor nhận Service nhân viên qua Dependency Injection.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public EmployeesController(
        // Ghi chú: Tham số employeeService cung cấp dữ liệu đầu vào cho hàm.
        IEmployeeService employeeService
    )
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _employeeService = employeeService;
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
        // Ghi chú: Tham số department cung cấp dữ liệu đầu vào cho hàm.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] string? department,
        // Ghi chú: Bộ lọc trạng thái hoạt động; null nghĩa là không lọc.
        // Ghi chú: Dấu ? cho biết tham số này được phép là null.
        [FromQuery] bool? isActive
    )
    {
        // Ghi chú: Danh sách nhân viên Service trả về.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var employees = await _employeeService.GetAllAsync(
            keyword,
            department,
            isActive
        );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(employees);
    }

    // Ghi chú: Endpoint GET dùng để đọc dữ liệu.
    [HttpGet("paged")]
    // Ghi chú: Lấy danh sách theo từng trang và trả thêm thông tin phân trang.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult<PagedEmployeeResponseDto>> GetPaged(
        // Ghi chú: Tham số query cung cấp dữ liệu đầu vào cho hàm.
        [FromQuery] EmployeePaginationQueryDto query
    )
    {
        // Ghi chú: Kết quả Service trả về cho Controller.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var result = await _employeeService.GetPagedAsync(
            query.Keyword,
            query.Department,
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
        // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: await chờ thao tác bất đồng bộ hoàn thành rồi mới dùng kết quả.
        var employee = await _employeeService.GetByIdAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
        if (employee is null)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
            return NotFound(new
            {
                message = "Không tìm thấy nhân viên."
            });
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(employee);
    }

    // Ghi chú: Endpoint POST dùng để tạo hoặc thực hiện một thao tác.
    [HttpPost]
    // Ghi chú: Nhận DTO tạo mới, gọi Service xử lý và trả kết quả.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task<ActionResult> Create(
        // Ghi chú: DTO chứa dữ liệu Frontend gửi lên.
        [FromBody] CreateEmployeeDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var employee =
                await _employeeService.CreateAsync(request);

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: CreatedAtAction trả HTTP 201 và địa chỉ xem bản ghi vừa tạo.
            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                employee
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
        [FromBody] UpdateEmployeeDto request
    )
    {
        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            // Ghi chú: Biến giữ một nhân viên đang được tìm hoặc xử lý.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var employee =
                await _employeeService.UpdateAsync(id, request);

            // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
            // Ghi chú: is null kiểm tra không tìm thấy hoặc chưa có dữ liệu.
            if (employee is null)
            {
                // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
                // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
                return NotFound(new
                {
                    message = "Không tìm thấy nhân viên."
                });
            }

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
            return Ok(employee);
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
            await _employeeService.DeactivateAsync(id);

        // Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
        // Ghi chú: Dấu ! đảo kết quả đúng thành sai và sai thành đúng.
        if (!success)
        {
            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            // Ghi chú: NotFound trả HTTP 404 khi không tìm thấy dữ liệu.
            return NotFound(new
            {
                message = "Không tìm thấy nhân viên."
            });
        }

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        // Ghi chú: Ok trả HTTP 200 kèm dữ liệu JSON.
        return Ok(new
        {
            message = "Đã ngừng hoạt động nhân viên."
        });
    }
}
