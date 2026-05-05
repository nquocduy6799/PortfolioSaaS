using Microsoft.EntityFrameworkCore;

namespace PortfolioSaaS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Models.UserProfile> UserProfiles => Set<Models.UserProfile>();
        public DbSet<Models.Project> Projects => Set<Models.Project>();
        public DbSet<Models.BlogPost> BlogPosts => Set<Models.BlogPost>();
        public DbSet<Models.ContactMessage> ContactMessages => Set<Models.ContactMessage>();
        public DbSet<Models.WorkExperience> WorkExperiences => Set<Models.WorkExperience>();
        public DbSet<Models.AdminUser> AdminUsers => Set<Models.AdminUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample blog posts
            modelBuilder.Entity<Models.BlogPost>().HasData(
                new Models.BlogPost 
                { 
                    Id = 1, 
                    Title = "Hướng dẫn ASP.NET Core MVC từ A-Z", 
                    Content = "Bài viết chi tiết về cách xây dựng ứng dụng web với ASP.NET Core MVC, Entity Framework, Cloudinary upload ảnh và TailwindCSS. Hành trình từ setup project đến deploy production.",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    ImagePath = ""
                },
                new Models.BlogPost 
                { 
                    Id = 2, 
                    Title = "Tích hợp Cloudinary upload ảnh vào ASP.NET", 
                    Content = "Hướng dẫn implement Cloudinary service để upload, quản lý và xóa ảnh trong ứng dụng ASP.NET Core. Bao gồm error handling và optimization cho production.",
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    ImagePath = ""
                },
                new Models.BlogPost 
                { 
                    Id = 3, 
                    Title = "Xây dựng Portfolio cá nhân với .NET 8", 
                    Content = "Kinh nghiệm thực tế build portfolio website với ASP.NET Core 8, EF Core migrations, authentication và responsive design sử dụng TailwindCSS. Code mẫu đầy đủ.",
                    CreatedAt = DateTime.UtcNow.AddDays(-4),
                    ImagePath = ""
                },
                new Models.BlogPost 
                { 
                    Id = 4, 
                    Title = "Best practices Entity Framework Core", 
                    Content = "10 best practices khi làm việc với EF Core: Lazy/Eager loading, migrations, performance optimization, concurrent handling và production deployment tips.",
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    ImagePath = ""
                }
            );
        }
    }
}
