using AssetFlow.Api.Data;
using AssetFlow.Api.Exceptions;
using AssetFlow.Api.Services.Implementations;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using AssetFlow.Api.Middleware;
// Tạo đối tượng cấu hình và đăng ký dịch vụ cho ứng dụng.
var builder = WebApplication.CreateBuilder(args);

// Đăng ký Controller để Backend nhận các HTTP request.
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Tự tạo phản hồi 400 khi Request DTO không hợp lệ.
        options.InvalidModelStateResponseFactory = context =>
        {
            // Gom lỗi Validation theo từng trường dữ liệu.
            var errors = context.ModelState
                .Where(entry =>
                    entry.Value?.Errors.Count > 0
                )
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors
                        .Select(error =>
                            string.IsNullOrWhiteSpace(
                                error.ErrorMessage
                            )
                                ? "Giá trị không hợp lệ."
                                : error.ErrorMessage
                        )
                        .ToArray()
                );

            var problemDetails =
                new ValidationProblemDetails(errors)
                {
                    Status =
                        StatusCodes.Status400BadRequest,

                    Title =
                        "Dữ liệu không hợp lệ",

                    Detail =
                        "Vui lòng kiểm tra lại các trường dữ liệu.",

                    Instance =
                        context.HttpContext.Request.Path
                };

            // Frontend hiện đọc thuộc tính message.
            problemDetails.Extensions["message"] =
                "Dữ liệu gửi lên không hợp lệ.";

            // Dùng để đối chiếu với log Backend.
            problemDetails.Extensions["traceId"] =
                context.HttpContext.TraceIdentifier;

            return new BadRequestObjectResult(
                problemDetails
            );
        };
    });
// Chuẩn hóa dữ liệu lỗi HTTP theo Problem Details.
builder.Services.AddProblemDetails();

// Đăng ký trình xử lý các exception ngoài dự kiến.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Tên chính sách cho phép Frontend gọi Backend.
const string FrontendCorsPolicy = "FrontendCors";

// Chỉ cho Frontend localhost:3000 gọi API khi phát triển.
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Tạo tài liệu OpenAPI để Swagger hiển thị các endpoint.
builder.Services.AddOpenApi();
// Đọc chuỗi kết nối SQL Server từ appsettings.
var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection"
    )
    ?? throw new InvalidOperationException(
        "Không tìm thấy connection string DefaultConnection."
    );

// Đăng ký DbContext và dùng SQL Server.
builder.Services.AddDbContext<AssetFlowDbContext>(
    options =>
        options.UseSqlServer(connectionString)
);

// Khi Controller cần Interface, hệ thống cung cấp Service tương ứng.
builder.Services.AddScoped<
    IAssetCategoryService,
    AssetCategoryService
>();

builder.Services.AddScoped<
    IAssetService,
    AssetService
>();

builder.Services.AddScoped<
    IEmployeeService,
    EmployeeService
>();

builder.Services.AddScoped<
    IAssetHandoverService,
    AssetHandoverService
>();

// Tạo ứng dụng sau khi đăng ký xong các dịch vụ.
var app = builder.Build();

// Đặt sớm trong pipeline để bắt các lỗi phát sinh
// từ những middleware và endpoint phía sau.
// Ghi lại phương thức, đường dẫn, trạng thái và thời gian xử lý request.
app.UseMiddleware<RequestLoggingMiddleware>();

// Bắt và chuẩn hóa các exception ngoài dự kiến.
app.UseExceptionHandler();

// Chỉ mở OpenAPI và Swagger trong môi trường Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "AssetFlow API v1"
        );
    });
}

// Áp dụng chính sách CORS đã khai báo.
app.UseCors(FrontendCorsPolicy);

// Tự chuyển HTTP sang HTTPS khi có cổng HTTPS.
app.UseHttpsRedirection();

// Kích hoạt các route được khai báo trong Controller.
app.MapControllers();

app.Logger.LogInformation(
    "AssetFlow API is starting in {Environment} environment.",
    app.Environment.EnvironmentName
);

// Khởi chạy Backend và chờ request.
app.Run();