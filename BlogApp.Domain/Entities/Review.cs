using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class Review
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string? ClientTitle { get; set; }
        public string? ClientCompany { get; set; }
        public string? ClientAvatarUrl { get; set; }
        public int Rating { get; set; } = 5; // 1-5
        public bool IsVisible { get; set; } = true;
        public int SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
