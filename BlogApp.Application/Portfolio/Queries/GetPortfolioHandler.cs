using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Queries
{
    public class GetPortfolioHandler : IRequestHandler<GetPortfolioQuery, PortfolioDto>
    {
        private readonly IUnitOfWork _uow;

        public GetPortfolioHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<PortfolioDto> Handle(
         GetPortfolioQuery request, CancellationToken ct)
        {
            // ← Chạy TUẦN TỰ — không dùng Task.WhenAll với cùng DbContext
            var about = await _uow.About.GetAsync(ct);
            var projects = await _uow.Projects.GetAllOrderedAsync(ct);
            var experiences = await _uow.Experiences.GetAllOrderedAsync(ct);
            var skills = await _uow.Skills.GetAllOrderedAsync(ct);
            var categories = await _uow.Skills.GetCategoriesAsync(ct);
            var certs = await _uow.Certifications.GetAllOrderedAsync(ct);
            var reviews = await _uow.Reviews.GetVisibleAsync(ct);

            return new PortfolioDto
            {
                About = about == null ? null : new AboutInfoDto
                {
                    FullName = about.FullName,
                    AvatarUrl = about.AvatarUrl,
                    Bio = about.Bio,
                    TitleTags = TryParseJson(about.TitleTags),
                    Email = about.Email,
                    Phone = about.Phone,
                    Location = about.Location,
                    GithubUrl = about.GithubUrl,
                    LinkedinUrl = about.LinkedinUrl,
                    WebsiteUrl = about.WebsiteUrl,
                    YearsExperience = about.YearsExperience,
                    ProjectsCompleted = about.ProjectsCompleted,
                    ClientsSatisfied = about.ClientsSatisfied
                },
                Projects = projects.Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    ShortDescription = p.ShortDescription,
                    ImageUrl = p.ImageUrl,
                    LiveUrl = p.LiveUrl,
                    GithubUrl = p.GithubUrl,
                    Tags = TryParseJson(p.Tags),
                    IsFeatured = p.IsFeatured,
                    SortOrder = p.SortOrder
                }).ToList(),
                Experiences = experiences.Select(e => new ExperienceDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Company = e.Company,
                    CompanyUrl = e.CompanyUrl,
                    Period = e.Period,
                    Location = e.Location,
                    Bullets = TryParseJson(e.Description),
                    IsCurrent = e.IsCurrent,
                    SortOrder = e.SortOrder
                }).ToList(),
                Skills = skills.Select(s => new SkillDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    IconUrl = s.IconUrl,
                    Category = s.Category,
                    SortOrder = s.SortOrder
                }).ToList(),
                SkillCategories = categories.ToList(),
                Certifications = certs.Select(c => new CertificationDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Issuer = c.Issuer,
                    ImageUrl = c.ImageUrl,
                    CertUrl = c.CertUrl,
                    IssuedAt = c.IssuedAt,
                    SortOrder = c.SortOrder
                }).ToList(),
                Reviews = reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    Content = r.Content,
                    ClientName = r.ClientName,
                    ClientTitle = r.ClientTitle,
                    ClientCompany = r.ClientCompany,
                    ClientAvatarUrl = r.ClientAvatarUrl,
                    Rating = r.Rating
                }).ToList()
            };
        }

        private static List<string> TryParseJson(string? json)
        {
            if (string.IsNullOrEmpty(json)) return new();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new();
            }
            catch
            {
                return new();
            }
        }
    }
}
