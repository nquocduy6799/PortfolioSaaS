# PortfolioSaaS

PortfolioSaaS là website portfolio cá nhân xây bằng ASP.NET Core 8 MVC, EF Core và SQL Server, tập trung giới thiệu hồ sơ, dự án, kinh nghiệm, blog và form liên hệ. Project có CRUD nội dung, đăng nhập admin, upload ảnh Cloudinary, responsive UI và phong cách Modern Minimalist SaaS, thể hiện khả năng full-stack .NET từ backend đến giao diện.

## Mục Tiêu

Xây dựng trang portfolio cá nhân chuyên nghiệp để giới thiệu kỹ năng, dự án, kinh nghiệm và bài viết blog. Thiết kế tối giản, hiện đại, responsive và tối ưu cho trải nghiệm người dùng.

## Công Nghệ Sử Dụng

| Công nghệ | Mô tả |
|---|---|
| ASP.NET Core 8 MVC | Backend framework |
| Entity Framework Core | ORM cho SQL Server |
| SQL Server LocalDB | Cơ sở dữ liệu |
| Bootstrap / CSS | Giao diện responsive |
| Cloudinary | Lưu trữ và quản lý hình ảnh |

## Tính Năng

- Quản lý hồ sơ cá nhân, dự án, kinh nghiệm làm việc và blog.
- Đăng ký, đăng nhập và phân quyền admin.
- CRUD nội dung qua giao diện quản trị.
- Upload ảnh dự án/blog lên Cloudinary.
- Form liên hệ lưu tin nhắn vào database.
- Giao diện responsive, phù hợp desktop và mobile.

## Cách Chạy

### 1. Clone repository

```bash
git clone https://github.com/nquocduy6799/PortfolioSaaS.git
cd PortfolioSaaS
```

### 2. Cấu hình database và Cloudinary

Cập nhật `appsettings.json` hoặc dùng biến môi trường cho connection string và Cloudinary:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioSaaSDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. Chạy migration

```bash
dotnet ef database update
```

### 4. Chạy ứng dụng

```bash
dotnet run
```

Truy cập: `http://localhost:5000`

## Link

- Website: https://quocdev.me
- GitHub: https://github.com/nquocduy6799/PortfolioSaaS

## Tác Giả

Quốc Duy - Full-Stack .NET Developer
