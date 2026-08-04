using System.Diagnostics;

namespace AssetFlow.Api.Middleware;

// Middleware ghi lại thông tin của mỗi request đi qua Backend.
public sealed class RequestLoggingMiddleware
{
    // Đại diện cho bước tiếp theo trong pipeline.
    private readonly RequestDelegate _next;
    // Dùng để ghi thông tin ra Terminal hoặc hệ thống log.
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }

    // Hàm được chạy tự động cho mỗi HTTP request.
    public async Task InvokeAsync(HttpContext context)
    {
        // Bắt đầu đo thời gian xử lý request.
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Chuyển request sang middleware hoặc Controller tiếp theo.
            await _next(context);
        }
        finally
        {
            // Dừng đồng hồ dù request thành công hay phát sinh lỗi.
            stopwatch.Stop();

            // Ghi phương thức, đường dẫn, mã HTTP, thời gian và TraceId.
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