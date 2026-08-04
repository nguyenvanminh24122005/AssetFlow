using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AssetFlow.Api.Exceptions;

// Bắt các lỗi ngoài dự kiến chưa được xử lý ở nơi khác.
public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    // Ghi chi tiết lỗi để kiểm tra trong log.
    private readonly ILogger<GlobalExceptionHandler> _logger;
    // Tạo phản hồi lỗi theo định dạng Problem Details.
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService
    )
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    // Xử lý exception và trả phản hồi 500 cho Frontend.
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        // Mã dùng để đối chiếu lỗi trên Frontend với log Backend.
        var traceId = httpContext.TraceIdentifier;

        // Ghi đầy đủ exception, request và TraceId.
        _logger.LogError(
            exception,
            "Unhandled exception while processing {Method} {Path}. TraceId: {TraceId}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            traceId
        );

        const string userMessage =
            "Đã xảy ra lỗi ngoài dự kiến. Vui lòng thử lại sau.";

        // Đặt mã HTTP 500 vì đây là lỗi hệ thống.
        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        // Tạo nội dung lỗi thân thiện, không lộ chi tiết kỹ thuật.
        var problemDetails = new ProblemDetails
        {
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

        // Ghi Problem Details thành JSON trả về Frontend.
        await _problemDetailsService.WriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception
            }
        );

        // true nghĩa là exception đã được xử lý.
        return true;
    }
}