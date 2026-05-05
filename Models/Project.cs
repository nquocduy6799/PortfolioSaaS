using System.ComponentModel.DataAnnotations;

namespace PortfolioSaaS.Models
{
    public class Project
    {
        public int Id { get; set; }

        public int? AdminUserId { get; set; }

        public AdminUser? AdminUser { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string GitHubLink { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ImagePath { get; set; } = string.Empty;
    }
}
