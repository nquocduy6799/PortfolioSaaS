using System.ComponentModel.DataAnnotations;

namespace PortfolioSaaS.Models
{
    /// <summary>ViewModel cho form chỉnh sửa trang About.</summary>
    public class EditAboutViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [MaxLength(100)]
        [Display(Name = "Họ Tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập chức danh.")]
        [MaxLength(150)]
        [Display(Name = "Chức Danh")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả ngắn.")]
        [MaxLength(300)]
        [Display(Name = "Mô Tả Ngắn (Bio)")]
        public string ShortBio { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả chi tiết.")]
        [MaxLength(2000)]
        [Display(Name = "Mô Tả Chi Tiết")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập kỹ năng.")]
        [MaxLength(500)]
        [Display(Name = "Kỹ Năng (phân cách bằng dấu phẩy)")]
        public string Skills { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Địa Điểm")]
        public string? Location { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [MaxLength(200)]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Url(ErrorMessage = "GitHub URL không hợp lệ (phải bắt đầu bằng https://).")]
        [MaxLength(300)]
        [Display(Name = "GitHub URL")]
        public string? GitHubUrl { get; set; }

        [Url(ErrorMessage = "LinkedIn URL không hợp lệ (phải bắt đầu bằng https://).")]
        [MaxLength(300)]
        [Display(Name = "LinkedIn URL")]
        public string? LinkedInUrl { get; set; }

        [Range(0, 50)]
        [Display(Name = "Số Năm Kinh Nghiệm")]
        public int YearsOfExperience { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Số Dự Án Hoàn Thành")]
        public int ProjectsCompleted { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Kinh Nghiệm (Năm|Chức vụ|Công ty|Mô tả; cách nhau bằng ;)")]
        public string ExperienceTimeline { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Display(Name = "Học Vấn (Năm|Bằng cấp|Trường; cách nhau bằng ;)")]
        public string Education { get; set; } = string.Empty;

        // File upload cho avatar — không bắt buộc (null = giữ ảnh cũ)
        [Display(Name = "Ảnh Đại Diện (JPG/PNG/WEBP, tối đa 5 MB)")]
        public IFormFile? AvatarFile { get; set; }

        // URL ảnh hiện tại (chỉ để hiển thị preview, không edit trực tiếp)
        public string? CurrentAvatarPath { get; set; }
    }
}
