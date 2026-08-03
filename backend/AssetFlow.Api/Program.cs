using AssetFlow.Api.Data;
using AssetFlow.Api.Exceptions;
using AssetFlow.Api.Services.Implementations;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using AssetFlow.Api.Middleware;
var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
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

const string FrontendCorsPolicy = "FrontendCors";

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

builder.Services.AddOpenApi();
var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection"
    )
    ?? throw new InvalidOperationException(
        "Không tìm thấy connection string DefaultConnection."
    );

builder.Services.AddDbContext<AssetFlowDbContext>(
    options =>
        options.UseSqlServer(connectionString)
);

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

var app = builder.Build();

// Đặt sớm trong pipeline để bắt các lỗi phát sinh
// từ những middleware và endpoint phía sau.
// Ghi lại phương thức, đường dẫn, trạng thái và thời gian xử lý request.
app.UseMiddleware<RequestLoggingMiddleware>();

// Bắt và chuẩn hóa các exception ngoài dự kiến.
app.UseExceptionHandler();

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

app.UseCors(FrontendCorsPolicy);

app.UseHttpsRedirection();

app.MapControllers();

app.Logger.LogInformation(
    "AssetFlow API is starting in {Environment} environment.",
    app.Environment.EnvironmentName
);

app.Run();