// Ghi chú: using nhập namespace System.Diagnostics để dùng các kiểu dữ liệu bên trong.
using System.Diagnostics;

// Ghi chú: namespace nhóm file này vào khu vực AssetFlow.Api.Middleware.
namespace AssetFlow.Api.Middleware;

// Ghi chú: Middleware ghi lại thông tin của mỗi request.
// Ghi chú: sealed nghĩa là không cho lớp khác kế thừa lớp này.
public sealed class RequestLoggingMiddleware
{
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _next chỉ được gán khi khởi tạo.
    // Ghi chú: _next giữ đối tượng RequestDelegate để lớp sử dụng.
    private readonly RequestDelegate _next;
    // Ghi chú: private: chỉ lớp này dùng được; readonly: biến _logger chỉ được gán khi khởi tạo.
    // Ghi chú: _logger giữ đối tượng ILogger<RequestLoggingMiddleware> để lớp sử dụng.
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    // Ghi chú: Constructor nhận bước xử lý tiếp theo và Logger.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    public RequestLoggingMiddleware(
        // Ghi chú: Đại diện cho bước tiếp theo trong pipeline xử lý request.
        RequestDelegate next,
        // Ghi chú: Dịch vụ ghi thông tin và lỗi ra hệ thống log.
        ILogger<RequestLoggingMiddleware> logger
    )
    {
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _next = next;
        // Ghi chú: Gán dependency được truyền vào cho biến của lớp để dùng ở các hàm khác.
        _logger = logger;
    }

    // Ghi chú: Cho request đi tiếp, đo thời gian và ghi log sau khi xử lý.
    // Ghi chú: public nghĩa là thành phần bên ngoài lớp có thể gọi hàm này.
    // Ghi chú: async cho phép dùng await để chờ database mà không chặn luồng xử lý.
    // Ghi chú: Task/ValueTask biểu diễn kết quả sẽ hoàn thành sau của thao tác bất đồng bộ.
    public async Task InvokeAsync(HttpContext context)
    {
        // Ghi chú: Đồng hồ dùng để đo thời gian xử lý request.
        // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
        var stopwatch = Stopwatch.StartNew();

        // Ghi chú: try bao phần có thể phát sinh lỗi để có thể bắt lỗi bên dưới.
        try
        {
            await _next(context);
        }
        // Ghi chú: finally luôn chạy dù phần try thành công hay xảy ra lỗi.
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                context.TraceIdentifier
            );
        }
    }
}
