# Product Management Web API 🚀

Đây là một dự án **RESTful Web API** được xây dựng bằng **ASP.NET Core 10 (Minimal APIs)** kết hợp với **Entity Framework Core (SQLite)**. Dự án được thiết kế theo tiêu chuẩn thực tế (Production-ready) để minh họa các khái niệm nâng cao trong lập trình Backend, rất phù hợp để làm Portfolio cho CV.

## ✨ Các tính năng nổi bật (Features)

*   **Kiến trúc Minimal APIs**: Code gọn gàng, chia nhỏ logic ra các file Endpoints riêng biệt (`ProductEndpoints`, `AuthEndpoints`) thay vì nhồi nhét vào `Program.cs`.
*   **Mô hình dữ liệu quan hệ (Relationship)**: Hỗ trợ quan hệ 1-N (Một Danh mục - Nhiều Sản phẩm) sử dụng EF Core.
*   **Data Transfer Objects (DTOs) & Validation**: Sử dụng DTO để tách biệt Model của Database và dữ liệu trả về cho người dùng. Xác thực dữ liệu đầu vào tự động bằng thư viện `MiniValidation`.
*   **Authentication & Authorization (Bảo mật JWT)**: 
    *   API Đăng ký / Đăng nhập sinh token JWT.
    *   Phân quyền Role-based: Ai cũng xem được danh sách (`GET`), chỉ user có Token mới được thêm/sửa (`POST`, `PUT`), và chỉ `Admin` mới được quyền xóa (`DELETE`).
*   **Phân trang & Tìm kiếm (Pagination & Search)**: Tối ưu hiệu năng khi lấy dữ liệu số lượng lớn.
*   **Global Exception Handling**: Quản lý lỗi tập trung bằng `IExceptionHandler` (chuẩn mới từ .NET 8), trả về lỗi dưới định dạng JSON chuẩn quốc tế `ProblemDetails`.
*   **API Documentation (Scalar)**: Tích hợp thư viện Scalar thay thế Swagger truyền thống, mang lại giao diện tài liệu API hiện đại, mượt mà và trực quan hơn.

---

## 🛠️ Công nghệ sử dụng (Tech Stack)

*   **Framework**: .NET 10 (C#)
*   **Database**: SQLite
*   **ORM**: Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite`)
*   **Security**: JSON Web Token (JWT) - `Microsoft.AspNetCore.Authentication.JwtBearer`
*   **Validation**: `MiniValidation`
*   **API Docs**: `Scalar.AspNetCore`

---

## 🚀 Hướng dẫn cài đặt và chạy dự án

### 1. Yêu cầu hệ thống
*   Đã cài đặt .NET SDK (phiên bản 8, 9 hoặc 10).
*   Đã cài đặt `dotnet ef` CLI (`dotnet tool install --global dotnet-ef`).

### 2. Cài đặt các gói phụ thuộc (Restore dependencies)
Mở Terminal tại thư mục gốc của dự án (`Day3_WebApi`) và chạy lệnh:
```bash
dotnet restore
```

### 3. Khởi tạo Cơ sở dữ liệu (Database Migration)
Ứng dụng sử dụng SQLite nên bạn không cần cài đặt SQL Server. Chỉ cần chạy lệnh sau để tự tạo file CSDL `product_api.db` và nạp dữ liệu mẫu (Seeding):
```bash
dotnet ef database update
```

### 4. Chạy dự án
```bash
dotnet run
```
Sau khi Server khởi động thành công, nó sẽ chạy ở địa chỉ `http://localhost:5100`.

### 5. Truy cập tài liệu API (Scalar UI)
Mở trình duyệt và truy cập:
👉 **`http://localhost:5100/scalar/v1`**

---

## 🔑 Tài khoản Test mặc định

Trong quá trình khởi tạo Database, hệ thống đã tự động tạo sẵn một tài khoản Quản trị viên (Admin):

*   **Username**: `admin`
*   **Password**: `admin123`

Bạn có thể dùng tài khoản này ở API `POST /api/auth/login` để lấy Token, phục vụ cho việc test các API thêm/sửa/xóa sản phẩm.

---

## 🗂️ Cấu trúc thư mục (Project Structure)

```text
Day3_WebApi/
├── Data/
│   └── AppDbContext.cs        # Cấu hình EF Core, DbSet và Seeding data
├── Endpoints/
│   ├── AuthEndpoints.cs       # Chứa logic Đăng ký, Đăng nhập, cấp Token
│   └── ProductEndpoints.cs    # Chứa logic CRUD Sản phẩm
├── Middlewares/
│   └── GlobalExceptionHandler.cs # Bắt và xử lý lỗi tập trung toàn hệ thống
├── Models/
│   ├── AuthDto.cs             # Các DTO liên quan đến xác thực
│   ├── Category.cs            # Entity Danh mục
│   ├── DTOs.cs                # Product DTO và Pagination
│   ├── Product.cs             # Entity Sản phẩm
│   └── User.cs                # Entity Người dùng
├── Program.cs                 # File khởi chạy cấu hình DI, Middleware
└── appsettings.json           # Cấu hình chuỗi kết nối và chuỗi bí mật JWT
```

---
*Dự án này là minh chứng rõ ràng cho việc nắm vững các khái niệm Cốt lõi của .NET Core Web API, sẵn sàng đáp ứng yêu cầu công việc thực tế.*
