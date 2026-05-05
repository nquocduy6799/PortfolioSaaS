# PortfolioSaaS

> Website portfolio cá nhân phong cách **Modern Minimalist SaaS** — lấy cảm hứng từ Linear, Vercel, Raycast.

## Mục Tiêu

Xây dựng trang portfolio cá nhân chuyên nghiệp để giới thiệu kỹ năng, dự án và bài viết blog. Thiết kế tối giản, hiện đại với hiệu ứng mượt mà, tối ưu hiệu năng.

## Công Nghệ Sử Dụng

| Công nghệ | Mô tả |
|---|---|
| **ASP.NET Core 8 MVC** | Backend framework |
| **Entity Framework Core** | ORM cho SQL Server |
| **TailwindCSS** | Utility-first CSS framework |
| **SQL Server (LocalDB)** | Cơ sở dữ liệu |
| **Inter Font** | Typography chính |

## Tính Năng

- **Hero Section** — radial-gradient zinc, accent indigo, tagline "Phát triển phần mềm với C#"
- **Projects** — Card floating với glow indigo, animation drag & drop
- **Blog** — Typography Inter, fade-in khi scroll
- **Contact** — Form backdrop-blur, gửi tin nhắn lưu vào database
- **Dark/Light Mode** — Chuyển mượt mà với transition-colors
- **Floating Navbar** — Backdrop-blur, ẩn khi scroll xuống
- **Responsive** — Hỗ trợ tất cả kích thước màn hình

## Cấu Trúc Thư Mục

```
PortfolioSaaS/
├── Controllers/
│   ├── HomeController.cs
│   ├── ProjectController.cs
│   ├── BlogController.cs
│   └── ContactController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── UserProfile.cs
│   ├── Project.cs
│   ├── BlogPost.cs
│   └── ContactMessage.cs
├── Views/
│   ├── Shared/_Layout.cshtml
│   ├── Home/Index.cshtml
│   ├── Project/Index.cshtml, Details.cshtml
│   ├── Blog/Index.cshtml, Details.cshtml
│   └── Contact/Index.cshtml
├── wwwroot/
│   ├── css/site.css
│   ├── js/site.js
│   └── images/
├── Program.cs
├── appsettings.json
└── README.md
```

## Cách Chạy

### 1. Clone repository

```bash
git clone https://github.com/quocdev/PortfolioSaaS.git
cd PortfolioSaaS/PortfolioSaaS
```

### 2. Cấu hình database

Cập nhật connection string trong `appsettings.json` nếu cần:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioSaaSDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. Chạy migration

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Chạy ứng dụng

```bash
dotnet run
```

Truy cập: `http://localhost:5000`

## Triển Khai

- **Azure App Service** — Deploy qua GitHub Actions hoặc Azure CLI
- **Domain**: [quocdev.me](https://quocdev.me) trỏ đến hosting

## Link Demo

- **Website**: [https://quocdev.me](https://quocdev.me)
- **GitHub**: [https://github.com/quocdev/PortfolioSaaS](https://github.com/quocdev/PortfolioSaaS)

## Tác Giả

**Quốc Dev** — Full-Stack .NET Developer

---

*Built with ❤️ using ASP.NET Core & TailwindCSS*
