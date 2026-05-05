using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddUserProfileDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarPath",
                table: "UserProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Education",
                table: "UserProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "UserProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExperienceTimeline",
                table: "UserProfiles",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GitHubUrl",
                table: "UserProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LinkedInUrl",
                table: "UserProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "UserProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ProjectsCompleted",
                table: "UserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ShortBio",
                table: "UserProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "YearsOfExperience",
                table: "UserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AvatarPath", "Education", "Email", "ExperienceTimeline", "GitHubUrl", "LinkedInUrl", "Location", "ProjectsCompleted", "ShortBio", "Skills", "YearsOfExperience" },
                values: new object[] { "/images/avatar.png", "2022|Kỹ sư Công nghệ Thông tin|Đại học Bách Khoa TP.HCM;2019|Chứng chỉ Microsoft Azure Developer|Microsoft;2018|Chứng chỉ C# Advanced|Coursera", "contact@quocdev.me", "2024|Senior .NET Developer|Tech Startup HCM|Dẫn dắt nhóm 5 developer xây dựng nền tảng SaaS B2B, kiến trúc microservices với .NET 8 và Azure;2022|Full-Stack Developer|Công ty Phần Mềm ABC|Phát triển hệ thống ERP nội bộ, tích hợp REST API với mobile apps, cải thiện hiệu năng 40%;2021|Junior .NET Developer|Freelance|Xây dựng web app thương mại điện tử và hệ thống quản lý cho các SME, làm việc với ASP.NET Core MVC và SQL Server", "https://github.com/quocdev", "https://linkedin.com/in/quocdev", "Hồ Chí Minh, Việt Nam", 20, "Tôi xây dựng phần mềm chất lượng cao, tập trung vào hiệu năng và trải nghiệm người dùng.", "C#, ASP.NET Core, Entity Framework, SQL Server, JavaScript, TailwindCSS, Azure, Docker, RabbitMQ, Redis", 4 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarPath",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "Education",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "ExperienceTimeline",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "GitHubUrl",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "LinkedInUrl",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "ProjectsCompleted",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "ShortBio",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "YearsOfExperience",
                table: "UserProfiles");

            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Skills",
                value: "C#, ASP.NET Core, Entity Framework, SQL Server, JavaScript, TailwindCSS, Azure");
        }
    }
}
