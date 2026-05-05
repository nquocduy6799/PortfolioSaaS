using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortfolioSaaS.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                columns: new[] { "Id", "AvatarPath", "Description", "Education", "Email", "ExperienceTimeline", "FullName", "GitHubUrl", "LinkedInUrl", "Location", "ProjectsCompleted", "ShortBio", "Skills", "Title", "YearsOfExperience" },
                values: new object[] { 1, "/images/avatar.png", "Phát triển phần mềm chất lượng cao với C# và hệ sinh thái .NET. Đam mê xây dựng sản phẩm SaaS hiện đại, tối ưu hiệu năng và trải nghiệm người dùng.", "2022|Kỹ sư Công nghệ Thông tin|Đại học Bách Khoa TP.HCM;2019|Chứng chỉ Microsoft Azure Developer|Microsoft;2018|Chứng chỉ C# Advanced|Coursera", "contact@quocdev.me", "2024|Senior .NET Developer|Tech Startup HCM|Dẫn dắt nhóm 5 developer xây dựng nền tảng SaaS B2B, kiến trúc microservices với .NET 8 và Azure;2022|Full-Stack Developer|Công ty Phần Mềm ABC|Phát triển hệ thống ERP nội bộ, tích hợp REST API với mobile apps, cải thiện hiệu năng 40%;2021|Junior .NET Developer|Freelance|Xây dựng web app thương mại điện tử và hệ thống quản lý cho các SME, làm việc với ASP.NET Core MVC và SQL Server", "Quốc Dev", "https://github.com/quocdev", "https://linkedin.com/in/quocdev", "Hồ Chí Minh, Việt Nam", 20, "Tôi xây dựng phần mềm chất lượng cao, tập trung vào hiệu năng và trải nghiệm người dùng.", "C#, ASP.NET Core, Entity Framework, SQL Server, JavaScript, TailwindCSS, Azure, Docker, RabbitMQ, Redis", "Full-Stack .NET Developer", 4 });

            migrationBuilder.InsertData(
                table: "WorkExperiences",
                columns: new[] { "Id", "Company", "Description", "Role", "SortOrder", "Year" },
                values: new object[,]
                {
                    { 1, "Tech Startup HCM", "Dẫn dắt nhóm 5 developer xây dựng nền tảng SaaS B2B, kiến trúc microservices với .NET 8 và Azure", "Senior .NET Developer", 1, "2024" },
                    { 2, "Công ty Phần Mềm ABC", "Phát triển hệ thống ERP nội bộ, tích hợp REST API với mobile apps, cải thiện hiệu năng 40%", "Full-Stack Developer", 2, "2022" },
                    { 3, "Freelance", "Xây dựng web app thương mại điện tử và hệ thống quản lý cho các SME, làm việc với ASP.NET Core MVC và SQL Server", "Junior .NET Developer", 3, "2021" }
                });
        }
    }
}
