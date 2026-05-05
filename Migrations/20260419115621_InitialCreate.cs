using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortfolioSaaS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlogPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogPosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    GitHubLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Skills = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BlogPosts",
                columns: new[] { "Id", "Content", "CreatedAt", "Title" },
                values: new object[,]
                {
                    { 1, "ASP.NET Core 8 mang đến nhiều cải tiến hiệu năng đáng kể. Trong bài viết này, chúng ta sẽ khám phá các tính năng mới và cách áp dụng chúng vào dự án thực tế...", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Bắt đầu với ASP.NET Core 8" },
                    { 2, "Clean Architecture giúp tách biệt các tầng logic, dễ bảo trì và mở rộng. Bài viết trình bày cách triển khai pattern này với C# và Entity Framework Core...", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Clean Architecture trong .NET" },
                    { 3, "Hướng dẫn từng bước deploy ứng dụng ASP.NET Core lên Azure App Service, cấu hình CI/CD với GitHub Actions và quản lý secrets an toàn...", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Deploy ứng dụng .NET lên Azure" }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Description", "GitHubLink", "ImagePath", "Title" },
                values: new object[,]
                {
                    { 1, "Website portfolio cá nhân phong cách Modern Minimalist SaaS, xây dựng bằng ASP.NET Core MVC & TailwindCSS.", "https://github.com/quocdev/PortfolioSaaS", "/images/project-portfolio.png", "PortfolioSaaS" },
                    { 2, "RESTful API quản lý công việc với Clean Architecture, CQRS và MediatR.", "https://github.com/quocdev/TaskFlowAPI", "/images/project-taskflow.png", "TaskFlow API" },
                    { 3, "Hệ thống thương mại điện tử microservices với Docker, RabbitMQ và Ocelot Gateway.", "https://github.com/quocdev/EShopMicro", "/images/project-eshop.png", "EShop Microservices" }
                });

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[] { "Id", "Description", "FullName", "Skills", "Title" },
                values: new object[] { 1, "Phát triển phần mềm chất lượng cao với C# và hệ sinh thái .NET. Đam mê xây dựng sản phẩm SaaS hiện đại, tối ưu hiệu năng và trải nghiệm người dùng.", "Quốc Dev", "C#, ASP.NET Core, Entity Framework, SQL Server, JavaScript, TailwindCSS, Azure", "Full-Stack .NET Developer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogPosts");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "UserProfiles");
        }
    }
}
