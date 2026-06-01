using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class Experience
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string? CompanyUrl { get; set; }
        public string Period { get; set; } = string.Empty; // "2023 - Present"
        public string? Location { get; set; }
        public string Description { get; set; } = string.Empty; // JSON array bullets
        public bool IsCurrent { get; set; } = false;
        public int SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
