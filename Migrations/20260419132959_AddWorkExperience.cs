using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortfolioSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkExperience : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkExperiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkExperiences", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkExperiences");
        }
    }
}
