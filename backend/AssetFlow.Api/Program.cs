using AssetFlow.Api.Data;
using AssetFlow.Api.Exceptions;
using AssetFlow.Api.Services.Implementations;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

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
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(FrontendCorsPolicy);

app.UseHttpsRedirection();

app.MapControllers();

app.Logger.LogInformation(
    "AssetFlow API is starting in {Environment} environment.",
    app.Environment.EnvironmentName
);

app.Run();