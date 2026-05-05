using System.ComponentModel.DataAnnotations;

namespace PortfolioSaaS.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        public int? AdminUserId { get; set; }

        public AdminUser? AdminUser { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        // Danh sách kỹ năng phân cách bằng dấu phẩy
        [MaxLength(500)]
        public string Skills { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        // --- Thông tin bổ sung cho trang About ---

        [MaxLength(500)]
        public string AvatarPath { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(300)]
        public string GitHubUrl { get; set; } = string.Empty;

        [MaxLength(300)]
        public string LinkedInUrl { get; set; } = string.Empty;

        // Số năm kinh nghiệm (dùng cho stats)
        public int YearsOfExperience { get; set; }

        // Số dự án đã hoàn thành
        public int ProjectsCompleted { get; set; }

        // Đoạn mô tả ngắn hiển thị dưới tên (bio ngắn)
        [MaxLength(300)]
        public string ShortBio { get; set; } = string.Empty;

        // JSON-like string cho timeline: "Năm|Chức vụ|Công ty|Mô tả;..."
        [MaxLength(2000)]
        public string ExperienceTimeline { get; set; } = string.Empty;

        // JSON-like string cho học vấn: "Năm|Bằng cấp|Trường;..."
        [MaxLength(1000)]
        public string Education { get; set; } = string.Empty;
    }
}
