// Ghi chú: using nhập namespace AssetFlow.Api.Data để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Data;
// Ghi chú: using nhập namespace AssetFlow.Api.Exceptions để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Exceptions;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Implementations để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Implementations;
// Ghi chú: using nhập namespace AssetFlow.Api.Services.Interfaces để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Services.Interfaces;
// Ghi chú: using nhập namespace Microsoft.EntityFrameworkCore để dùng các kiểu dữ liệu bên trong.
using Microsoft.EntityFrameworkCore;
// Ghi chú: using nhập namespace Microsoft.AspNetCore.Mvc để dùng các kiểu dữ liệu bên trong.
using Microsoft.AspNetCore.Mvc;
// Ghi chú: using nhập namespace AssetFlow.Api.Middleware để dùng các kiểu dữ liệu bên trong.
using AssetFlow.Api.Middleware;
// Ghi chú: Biến builder dùng để đăng ký và cấu hình các dịch vụ của ứng dụng.
// Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
var builder = WebApplication.CreateBuilder(args);

builder.Services
    // Ghi chú: Đăng ký Controller để ứng dụng nhận các API request.
    .AddControllers()
    // Ghi chú: Tùy chỉnh phản hồi khi DTO không hợp lệ.
    .ConfigureApiBehaviorOptions(options =>
    {
        // Ghi chú: Gán giá trị mới cho options.InvalidModelStateResponseFactory.
        options.InvalidModelStateResponseFactory = context =>
        {
            // Ghi chú: Tập hợp lỗi validation được gom theo tên trường.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
            var errors = context.ModelState
                // Ghi chú: Lọc các bản ghi thỏa điều kiện.
                .Where(entry =>
                    // Ghi chú: ?. chỉ truy cập tiếp khi đối tượng bên trái không phải null.
                    entry.Value?.Errors.Count > 0
                )
                // Ghi chú: Chuyển dữ liệu thành từ điển để tra cứu nhanh theo khóa.
                .ToDictionary(
                    // Ghi chú: => tạo biểu thức lambda; tên bên trái đại diện cho từng phần tử đang xét.
                    entry => entry.Key,
                    // Ghi chú: Dấu ! sau giá trị báo cho C# rằng lập trình viên chắc chắn giá trị không null.
                    entry => entry.Value!.Errors
                        // Ghi chú: Chọn các trường cần dùng hoặc chuyển sang DTO.
                        .Select(error =>
                            string.IsNullOrWhiteSpace(
                                error.ErrorMessage
                            )
                                ? "Giá trị không hợp lệ."
                                : error.ErrorMessage
                        )
                        .ToArray()
                );

            // Ghi chú: Đối tượng chứa thông tin lỗi theo chuẩn Problem Details.
            // Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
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

            // Ghi chú: return kết thúc hàm và gửi kết quả về nơi đã gọi hàm.
            return new BadRequestObjectResult(
                problemDetails
            );
        };
    });
// Chuẩn hóa dữ liệu lỗi HTTP theo Problem Details.
// Ghi chú: Đăng ký định dạng lỗi chuẩn Problem Details.
builder.Services.AddProblemDetails();

// Đăng ký trình xử lý các exception ngoài dự kiến.
// Ghi chú: Đăng ký bộ xử lý lỗi ngoài dự kiến.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Ghi chú: Tên cố định của chính sách CORS dành cho Frontend.
// Ghi chú: const là hằng số và không được thay đổi sau khi khai báo.
const string FrontendCorsPolicy = "FrontendCors";

// Ghi chú: Đăng ký chính sách cho phép Frontend gọi Backend.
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

// Ghi chú: Đăng ký tài liệu OpenAPI để Swagger có thể hiển thị API.
builder.Services.AddOpenApi();

// Ghi chú: Chuỗi kết nối cho biết Backend sẽ kết nối SQL Server nào.
// Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
var connectionString =
    // Ghi chú: Đọc chuỗi kết nối từ appsettings.
    builder.Configuration.GetConnectionString(
        "DefaultConnection"
    )
    // Ghi chú: ?? dùng giá trị bên phải khi giá trị bên trái là null.
    ?? throw new InvalidOperationException(
        "Không tìm thấy connection string DefaultConnection."
    );

// Ghi chú: Đăng ký DbContext và cấu hình SQL Server.
builder.Services.AddDbContext<AssetFlowDbContext>(
    options =>
        // Ghi chú: Yêu cầu Entity Framework Core sử dụng SQL Server.
        options.UseSqlServer(connectionString)
);

// Ghi chú: Đăng ký Interface với Service thực hiện trong mỗi request.
builder.Services.AddScoped<
    IAssetCategoryService,
    AssetCategoryService
>();

// Ghi chú: Đăng ký Interface với Service thực hiện trong mỗi request.
builder.Services.AddScoped<
    IAssetService,
    AssetService
>();

// Ghi chú: Đăng ký Interface với Service thực hiện trong mỗi request.
builder.Services.AddScoped<
    IEmployeeService,
    EmployeeService
>();

// Ghi chú: Đăng ký Interface với Service thực hiện trong mỗi request.
builder.Services.AddScoped<
    IAssetHandoverService,
    AssetHandoverService
>();

// Ghi chú: Biến app là ứng dụng đã được tạo từ builder.
// Ghi chú: var để C# tự suy ra kiểu dữ liệu từ giá trị bên phải.
var app = builder.Build();

// Đặt sớm trong pipeline để bắt các lỗi phát sinh
// từ những middleware và endpoint phía sau.
// Ghi lại phương thức, đường dẫn, trạng thái và thời gian xử lý request.
// Ghi chú: Cho request đi qua middleware ghi log.
app.UseMiddleware<RequestLoggingMiddleware>();

// Bắt và chuẩn hóa các exception ngoài dự kiến.
// Ghi chú: Bật xử lý lỗi toàn cục.
app.UseExceptionHandler();

// Ghi chú: if kiểm tra điều kiện; khối bên dưới chỉ chạy khi điều kiện đúng.
if (app.Environment.IsDevelopment())
{
    // Ghi chú: Mở endpoint chứa tài liệu OpenAPI.
    app.MapOpenApi();

    // Ghi chú: Bật giao diện Swagger trong môi trường Development.
    app.UseSwaggerUI(options =>
    {
        // Ghi chú: Cho Swagger UI đọc tài liệu API từ endpoint OpenAPI có sẵn.
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "AssetFlow API v1"
        );
    });
}

// Ghi chú: Áp dụng chính sách CORS đã đăng ký.
app.UseCors(FrontendCorsPolicy);

// Ghi chú: Chuyển request HTTP sang HTTPS khi có cấu hình HTTPS.
app.UseHttpsRedirection();

// Ghi chú: Kích hoạt các route được khai báo trong Controller.
app.MapControllers();

// Ghi chú: Ghi thông tin khởi động vào log.
app.Logger.LogInformation(
    "AssetFlow API is starting in {Environment} environment.",
    app.Environment.EnvironmentName
);

// Ghi chú: Khởi chạy Backend và chờ request.
app.Run();
