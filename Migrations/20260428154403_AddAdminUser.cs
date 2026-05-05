using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortfolioSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUsers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BlogPosts",
                columns: new[] { "Id", "Content", "CreatedAt", "ImagePath", "Title" },
                values: new object[,]
                {
                    { 1, "Bài viết chi tiết về cách xây dựng ứng dụng web với ASP.NET Core MVC, Entity Framework, Cloudinary upload ảnh và TailwindCSS. Hành trình từ setup project đến deploy production.", new DateTime(2026, 4, 18, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9576), "", "Hướng dẫn ASP.NET Core MVC từ A-Z" },
                    { 2, "Hướng dẫn implement Cloudinary service để upload, quản lý và xóa ảnh trong ứng dụng ASP.NET Core. Bao gồm error handling và optimization cho production.", new DateTime(2026, 4, 21, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9582), "", "Tích hợp Cloudinary upload ảnh vào ASP.NET" },
                    { 3, "Kinh nghiệm thực tế build portfolio website với ASP.NET Core 8, EF Core migrations, authentication và responsive design sử dụng TailwindCSS. Code mẫu đầy đủ.", new DateTime(2026, 4, 24, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9583), "", "Xây dựng Portfolio cá nhân với .NET 8" },
                    { 4, "10 best practices khi làm việc với EF Core: Lazy/Eager loading, migrations, performance optimization, concurrent handling và production deployment tips.", new DateTime(2026, 4, 27, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9584), "", "Best practices Entity Framework Core" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminUsers");

            migrationBuilder.DeleteData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
