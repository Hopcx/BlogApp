using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.DTOs
{
    public class ProjectDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }
        public string? LiveUrl { get; set; }
        public string? GithubUrl { get; set; }
        public List<string> Tags { get; set; } = new();
        public bool IsFeatured { get; set; }
        public int SortOrder { get; set; }
    }

    public class ExperienceDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string? CompanyUrl { get; set; }
        public string Period { get; set; } = string.Empty;
        public string? Location { get; set; }
        public List<string> Bullets { get; set; } = new();
        public bool IsCurrent { get; set; }
        public int SortOrder { get; set; }
    }

    public class SkillDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? IconUrl { get; set; }
        public string Category { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    public class CertificationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Issuer { get; set; }
        public string? ImageUrl { get; set; }
        public string? CertUrl { get; set; }
        public DateTime IssuedAt { get; set; }
        public int SortOrder { get; set; }
    }

    public class ReviewDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string? ClientTitle { get; set; }
        public string? ClientCompany { get; set; }
        public string? ClientAvatarUrl { get; set; }
        public int Rating { get; set; }
    }

    public class AboutInfoDto
    {
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string Bio { get; set; } = string.Empty;
        public List<string> TitleTags { get; set; } = new();
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Location { get; set; }
        public string? GithubUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public int YearsExperience { get; set; }
        public int ProjectsCompleted { get; set; }
        public int ClientsSatisfied { get; set; }
    }
}
