# AssetFlow

**AssetFlow** là hệ thống quản lý tài sản và quy trình bàn giao tài sản trong công ty.

Dự án được xây dựng trong quá trình thực tập nhằm áp dụng các kiến thức về Git, GitHub, ASP.NET Core Web API, Entity Framework Core, SQL Server, Next.js và TypeScript vào một sản phẩm Full-stack hoàn chỉnh.

## Thông tin dự án

- Tên dự án: AssetFlow
- Loại dự án: Full-stack Web Application
- Người thực hiện: Nguyễn Văn Minh
- Đơn vị thực tập: Công ty Công nghệ Hinet
- Mục tiêu: Quản lý tài sản, nhân viên và toàn bộ vòng đời bàn giao – thu hồi tài sản

## Chức năng chính

### Tổng quan

- Thống kê tổng số tài sản
- Thống kê tài sản sẵn sàng
- Thống kê tài sản đang sử dụng
- Thống kê tài sản đang bảo trì
- Thống kê nhân viên đang hoạt động
- Hiển thị các phiếu bàn giao gần đây

### Danh mục tài sản

- Xem danh sách danh mục
- Tìm kiếm và lọc trạng thái
- Thêm danh mục
- Cập nhật danh mục
- Ngừng hoạt động danh mục
- Kích hoạt lại danh mục
- Chặn trùng mã danh mục
- Không cho ngừng danh mục đang chứa tài sản

### Quản lý tài sản

- Xem danh sách và chi tiết tài sản
- Tìm kiếm và lọc theo trạng thái
- Thêm tài sản
- Cập nhật tài sản
- Liên kết tài sản với danh mục
- Kiểm tra trùng mã tài sản và Serial Number
- Quản lý trạng thái tài sản

Các trạng thái đang sử dụng:

- `Available`: Sẵn sàng
- `PendingHandover`: Đang chờ bàn giao
- `InUse`: Đang sử dụng
- `Maintenance`: Đang bảo trì
- `Damaged`: Hư hỏng
- `Lost`: Thất lạc
- `Liquidated`: Đã thanh lý

### Quản lý nhân viên

- Xem danh sách và chi tiết nhân viên
- Tìm kiếm và lọc
- Thêm nhân viên
- Cập nhật nhân viên
- Ngừng hoạt động bằng xóa mềm
- Chặn trùng mã nhân viên hoặc email

### Phiếu bàn giao

- Xem danh sách phiếu bàn giao
- Thống kê và lọc theo trạng thái
- Lập phiếu bàn giao dạng nháp
- Chọn nhân viên đang hoạt động
- Chọn một hoặc nhiều tài sản đang sẵn sàng
- Xem chi tiết phiếu
- Xác nhận bàn giao
- Trả từng tài sản
- Hủy phiếu nháp
- Tự động cập nhật trạng thái tài sản sau mỗi thao tác

## Luồng nghiệp vụ bàn giao

```text
Available
    ↓ Lập phiếu nháp
PendingHandover
    ↓ Xác nhận bàn giao
InUse
    ↓ Trả tài sản
Available hoặc Damaged
```

Trạng thái phiếu bàn giao:

```text
Draft
    ↓ Xác nhận
Completed
    ↓ Trả một phần
PartiallyReturned
    ↓ Trả toàn bộ
Returned
```

Phiếu `Draft` cũng có thể được chuyển sang `Cancelled`. Khi đó, tài sản đang được giữ chỗ sẽ trở lại trạng thái `Available`.

## Công nghệ sử dụng

### Backend

- ASP.NET Core Web API
- .NET 9
- Entity Framework Core 9
- SQL Server
- Dependency Injection
- DTO và Service Layer
- Code First Migration

### Frontend

- Next.js 16
- React
- TypeScript
- Tailwind CSS
- Lucide React
- Fetch API

### Công cụ

- Visual Studio Code
- SQL Server Management Studio
- Git
- GitHub
- Postman hoặc trình duyệt để kiểm tra API

## Kiến trúc tổng quan

```text
Next.js Frontend
       ↓ HTTP/JSON
ASP.NET Core Controller
       ↓
Service Layer
       ↓
Entity Framework Core
       ↓
SQL Server
```

Backend được tổ chức theo các phần chính:

```text
Controller
DTO
Service Interface
Service Implementation
Entity
DbContext
Migration
```

Frontend được tổ chức theo:

```text
App Router
Pages
Reusable Components
API Helper
TypeScript Types
```

## Cấu trúc thư mục

```text
AssetFlow/
├── backend/
│   └── AssetFlow.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Entities/
│       ├── Enums/
│       ├── Migrations/
│       ├── Services/
│       ├── Program.cs
│       └── appsettings.json
├── frontend/
│   ├── app/
│   │   ├── assets/
│   │   ├── categories/
│   │   ├── dashboard/
│   │   ├── employees/
│   │   └── handovers/
│   ├── components/
│   ├── lib/
│   ├── types/
│   └── package.json
├── database/
├── documents/
├── AssetFlow.sln
└── README.md
```

## Yêu cầu môi trường

Cần cài đặt:

- .NET SDK 9
- Node.js
- npm
- SQL Server
- SQL Server Management Studio
- Git

## Cấu hình cơ sở dữ liệu

Database sử dụng:

```text
AssetFlowDb
```

SQL Server:

```text
localhost
```

Phương thức xác thực:

```text
Windows Authentication
```

Kiểm tra chuỗi kết nối trong:

```text
backend/AssetFlow.Api/appsettings.json
```

Ví dụ:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AssetFlowDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Không đưa mật khẩu hoặc thông tin nhạy cảm lên GitHub.

## Khởi tạo Database

Di chuyển vào thư mục Backend:

```powershell
cd "D:\CÔNG VIỆC HINET\AssetFlow\backend\AssetFlow.Api"
```

Cập nhật database từ migration:

```powershell
dotnet ef database update
```

Nếu chưa cài công cụ Entity Framework CLI:

```powershell
dotnet tool install --global dotnet-ef
```

## Cấu hình Frontend

Tạo file:

```text
frontend/.env.local
```

Nội dung:

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5157
```

File `.env.local` không nên được commit nếu chứa cấu hình riêng hoặc thông tin nhạy cảm.

## Chạy Backend

Mở một Terminal:

```powershell
cd "D:\CÔNG VIỆC HINET\AssetFlow\backend\AssetFlow.Api"
dotnet run
```

Backend mặc định chạy tại:

```text
http://localhost:5157
```

Ví dụ endpoint kiểm tra:

```text
http://localhost:5157/api/assets
```

## Chạy Frontend

Mở Terminal khác:

```powershell
cd "D:\CÔNG VIỆC HINET\AssetFlow\frontend"
npm install
npm run dev
```

Frontend chạy tại:

```text
http://localhost:3000
```

Trang chính:

```text
http://localhost:3000/dashboard
```

## Build kiểm tra

### Backend

```powershell
cd "D:\CÔNG VIỆC HINET\AssetFlow\backend\AssetFlow.Api"
dotnet build
```

### Frontend

```powershell
cd "D:\CÔNG VIỆC HINET\AssetFlow\frontend"
npm run build
```

## API chính

### Danh mục tài sản

```text
/api/asset-categories
```

### Tài sản

```text
/api/assets
```

### Nhân viên

```text
/api/employees
```

### Phiếu bàn giao

```text
GET  /api/asset-handovers
GET  /api/asset-handovers/{id}
POST /api/asset-handovers
POST /api/asset-handovers/{id}/confirm
POST /api/asset-handovers/{handoverId}/items/{itemId}/return
POST /api/asset-handovers/{id}/cancel
```

## Quy trình Git

Dự án áp dụng quy trình làm việc theo feature branch:

```text
main
→ tạo feature branch
→ phát triển chức năng
→ build và kiểm thử
→ commit
→ push
→ tạo Pull Request
→ review và merge
→ đồng bộ main
→ xóa feature branch
```

Ví dụ:

```powershell
git switch main
git pull origin main
git switch -c feature/ten-chuc-nang
```

Không commit chức năng trực tiếp vào `main`.

## Kịch bản demo đề xuất

1. Mở Dashboard và giới thiệu các số liệu thống kê.
2. Tạo hoặc cập nhật một danh mục tài sản.
3. Tạo tài sản mới thuộc danh mục.
4. Tạo nhân viên mới.
5. Lập phiếu bàn giao cho nhân viên.
6. Chọn tài sản đang `Available`.
7. Xác nhận bàn giao và kiểm tra tài sản chuyển sang `InUse`.
8. Trả tài sản và kiểm tra tài sản trở lại `Available`.
9. Lập một phiếu nháp khác rồi hủy phiếu.
10. Kiểm tra dữ liệu trong SQL Server.

## Những kiến thức đã áp dụng

- Thiết kế cơ sở dữ liệu quan hệ
- Khóa chính và khóa ngoại
- Unique Index
- Entity Framework Core Migration
- RESTful API
- Dependency Injection
- Service Layer
- DTO
- Validation và xử lý xung đột dữ liệu
- React State và Effect
- Gọi API bất đồng bộ
- TypeScript
- Responsive UI
- Git branch và Pull Request

## Hướng phát triển tiếp theo

- Đăng nhập và xác thực
- Phân quyền người dùng
- Phân trang dữ liệu
- Logging
- Xử lý lỗi tập trung
- Unit test và integration test
- Lịch sử thay đổi tài sản
- Xuất biên bản bàn giao PDF
- Docker hóa ứng dụng
- Triển khai lên môi trường thử nghiệm

## Tác giả

**Nguyễn Văn Minh**

Thực tập sinh tại **Công ty Công nghệ Hinet**.