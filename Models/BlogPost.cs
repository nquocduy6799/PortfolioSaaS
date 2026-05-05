using System.ComponentModel.DataAnnotations;

namespace PortfolioSaaS.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        public int? AdminUserId { get; set; }

        public AdminUser? AdminUser { get; set; }

        [Required, MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string ImagePath { get; set; } = string.Empty;
    }
}
