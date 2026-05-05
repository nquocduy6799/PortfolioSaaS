using System.ComponentModel.DataAnnotations;

namespace PortfolioSaaS.Models
{
    public class WorkExperience
    {
        public int Id { get; set; }

        public int? AdminUserId { get; set; }

        public AdminUser? AdminUser { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập năm.")]
        [MaxLength(20)]
        [Display(Name = "Năm")]
        public string Year { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập chức vụ.")]
        [MaxLength(150)]
        [Display(Name = "Chức Vụ")]
        public string Role { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên công ty.")]
        [MaxLength(200)]
        [Display(Name = "Công Ty")]
        public string Company { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Display(Name = "Mô Tả")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Thứ Tự Hiển Thị")]
        public int SortOrder { get; set; }
    }
}
