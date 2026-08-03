// Ghi chú: using nhập namespace Microsoft.AspNetCore.Diagnostics để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Diagnostics;
// Ghi chú: using nhập namespace Microsoft.AspNetCore.Http để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Http;
// Ghi chú: using nhập namespace Microsoft.AspNetCore.Mvc để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Mvc;
// Ghi chú: using nhập namespace Microsoft.Extensions.Logging để dùng các kiểu dữ liệu bên trong.
using Microsoft.Extensions.Logging;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Exceptions.
namespace AssetFlow.Api.Exceptions;

// Ghi chú: Lớp bắt và trả lỗi ngoài dự kiến theo một định dạng chung.
// Ghi chú: sealed nghĩa là không cho lớp khác kế thừa lớp này.
public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _logger chỉ được gán khi khởi tạo.
    // Ghi chú: _logger giữ đối tượng ILogger<GlobalExceptionHandler> để lớp sử dụng.
    private readonly ILogger<GlobalExceptionHandler> _logger;
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _problemDetailsService chỉ được gán khi khởi tạo.
    // Ghi chú: _problemDetailsService giữ đối tượng IProblemDetailsService để lớp sử dụng.
    private readonly IProblemDetailsService _problemDetailsService;

    // Ghi chú: Constructor nhận Logger và dịch vụ tạo ProblemDetails.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public GlobalExceptionHandler(
        // Ghi chú: Dịch vụ ghi thông tin và lỗi ra hệ thống log.
        ILogger<GlobalExceptionHandler> logger,
        // Ghi chú: Dịch vụ tạo và gửi phản hồi lỗi Problem Details.
        IProblemDetailsService problemDetailsService
    )
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _logger = logger;
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _problemDetailsService = problemDetailsService;
    }

    // Ghi chú: Ghi log lỗi, tạo ProblemDetails và trả HTTP 500.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async ValueTask<bool> TryHandleAsync(
        // Ghi chú: Chứa request, response và thông tin của lần gọi API.
        HttpContext httpContext,
        // Ghi chú: Đối tượng chứa thông tin lỗi vừa xảy ra.
        Exception exception,
        // Ghi chú: Tín hiệu cho phép hủy thao tác bất đồng bộ khi request dừng.
        CancellationToken cancellationToken
    )
    {
        // Ghi chú: Mã theo dõi giúp đối chiếu lỗi trên giao diện với log Backend.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var traceId = httpContext.TraceIdentifier;

        _logger.LogError(
            exception,
            "Unhandled exception while processing {Method} {Path}. TraceId: {TraceId}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            traceId
        );

        // Ghi chú: Thông báo lỗi an toàn để gửi cho người dùng.
        // Ghi chú: const là hằng số và không được thay đổi sau khi khai báo.
        const string userMessage =
            "Đã xảy ra lỗi ngoài dự kiến. Vui lòng thử lại sau.";

        // Ghi chú: Gán giá trị mới cho httpContext.Response.StatusCode.
        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        // Ghi chú: Đối tượng chứa thông tin lỗi theo chuẩn Problem Details.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        // Ghi chú: new tạo một đối tượng mới trong bộ nhớ.
        var problemDetails = new ProblemDetails
        {
            // Ghi chú: Gán trường Status cho đối tượng kết quả.
            Status = StatusCodes.Status500InternalServerError,
            Title = "Lỗi hệ thống",
            Detail = userMessage,
            Instance = httpContext.Request.Path
        };

        // Frontend hiện đang đọc thuộc tính "message"
        // khi Backend trả về lỗi.
        problemDetails.Extensions["message"] = userMessage;

        // Dùng traceId để đối chiếu lỗi trên giao diện
        // với log trong Terminal hoặc hệ thống logging.
        problemDetails.Extensions["traceId"] = traceId;

        await _problemDetailsService.WriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception
            }
        );

        // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
        return true;
    }
}
