using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddContentOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdminUserId",
                table: "WorkExperiences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminUserId",
                table: "UserProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminUserId",
                table: "Projects",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminUserId",
                table: "BlogPosts",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AdminUserId", "CreatedAt" },
                values: new object[] { null, new DateTime(2026, 4, 20, 10, 40, 23, 818, DateTimeKind.Utc).AddTicks(4611) });

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AdminUserId", "CreatedAt" },
                values: new object[] { null, new DateTime(2026, 4, 23, 10, 40, 23, 818, DateTimeKind.Utc).AddTicks(4617) });

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AdminUserId", "CreatedAt" },
                values: new object[] { null, new DateTime(2026, 4, 26, 10, 40, 23, 818, DateTimeKind.Utc).AddTicks(4618) });

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AdminUserId", "CreatedAt" },
                values: new object[] { null, new DateTime(2026, 4, 29, 10, 40, 23, 818, DateTimeKind.Utc).AddTicks(4620) });

            migrationBuilder.Sql("""
                DECLARE @FirstAdminUserId int;
                SELECT TOP(1) @FirstAdminUserId = [Id] FROM [AdminUsers] ORDER BY [Id];

                IF @FirstAdminUserId IS NOT NULL
                BEGIN
                    UPDATE [UserProfiles] SET [AdminUserId] = @FirstAdminUserId WHERE [AdminUserId] IS NULL;
                    UPDATE [Projects] SET [AdminUserId] = @FirstAdminUserId WHERE [AdminUserId] IS NULL;
                    UPDATE [BlogPosts] SET [AdminUserId] = @FirstAdminUserId WHERE [AdminUserId] IS NULL;
                    UPDATE [WorkExperiences] SET [AdminUserId] = @FirstAdminUserId WHERE [AdminUserId] IS NULL;
                END
                """);

            migrationBuilder.CreateIndex(
                name: "IX_WorkExperiences_AdminUserId",
                table: "WorkExperiences",
                column: "AdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AdminUserId",
                table: "UserProfiles",
                column: "AdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_AdminUserId",
                table: "Projects",
                column: "AdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_AdminUserId",
                table: "BlogPosts",
                column: "AdminUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_BlogPosts_AdminUsers_AdminUserId",
                table: "BlogPosts",
                column: "AdminUserId",
                principalTable: "AdminUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_AdminUsers_AdminUserId",
                table: "Projects",
                column: "AdminUserId",
                principalTable: "AdminUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfiles_AdminUsers_AdminUserId",
                table: "UserProfiles",
                column: "AdminUserId",
                principalTable: "AdminUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkExperiences_AdminUsers_AdminUserId",
                table: "WorkExperiences",
                column: "AdminUserId",
                principalTable: "AdminUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BlogPosts_AdminUsers_AdminUserId",
                table: "BlogPosts");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_AdminUsers_AdminUserId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProfiles_AdminUsers_AdminUserId",
                table: "UserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkExperiences_AdminUsers_AdminUserId",
                table: "WorkExperiences");

            migrationBuilder.DropIndex(
                name: "IX_WorkExperiences_AdminUserId",
                table: "WorkExperiences");

            migrationBuilder.DropIndex(
                name: "IX_UserProfiles_AdminUserId",
                table: "UserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Projects_AdminUserId",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_BlogPosts_AdminUserId",
                table: "BlogPosts");

            migrationBuilder.DropColumn(
                name: "AdminUserId",
                table: "WorkExperiences");

            migrationBuilder.DropColumn(
                name: "AdminUserId",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "AdminUserId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "AdminUserId",
                table: "BlogPosts");

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 18, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9576));

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 21, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9582));

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 24, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9583));

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 27, 15, 44, 1, 485, DateTimeKind.Utc).AddTicks(9584));
        }
    }
}
