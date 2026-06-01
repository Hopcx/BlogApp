using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class AboutInfo
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string Bio { get; set; } = string.Empty;
        public string TitleTags { get; set; } = string.Empty; // JSON ["Full Stack", "Mobile", "Web"]
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Location { get; set; }
        public string? GithubUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public int YearsExperience { get; set; }
        public int ProjectsCompleted { get; set; }
        public int ClientsSatisfied { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
