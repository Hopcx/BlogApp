using BlogApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure.Persistence
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!await context.AboutInfos.AnyAsync())
            {
                await context.AboutInfos.AddAsync(new AboutInfo
                {
                    Id = Guid.NewGuid(),
                    FullName = "Nguyễn Văn A",
                    Bio = "Full Stack Developer với 3+ năm kinh nghiệm xây dựng web và mobile apps.",
                    TitleTags = JsonSerializer.Serialize(new[]
                        { "Full Stack Developer", "Mobile Developer", "Web Developer" }),
                    Email = "contact@hopcx.dev",
                    Location = "Hà Nội, Việt Nam",
                    GithubUrl = "https://github.com/hopcx",
                    LinkedinUrl = "https://linkedin.com/in/hopcx",
                    YearsExperience = 3,
                    ProjectsCompleted = 20,
                    ClientsSatisfied = 15
                });
            }

            // Seed Projects
            if (!await context.Projects.AnyAsync())
            {
                await context.Projects.AddRangeAsync(new[]
                {
                    new Project
                    {
                        Id = Guid.NewGuid(),
                        Title = "BlogApp CMS",
                        ShortDescription = "Hệ thống Blog CMS Clean Architecture",
                        Description = "Full stack blog system với .NET 8 + React",
                        Tags = JsonSerializer.Serialize(new[] { ".NET", "React", "SQL Server" }),
                        IsFeatured = true,
                        SortOrder = 1
                    },
                    new Project
                    {
                        Id = Guid.NewGuid(),
                        Title = "Portfolio Website",
                        ShortDescription = "Personal portfolio với CMS",
                        Description = "Single page portfolio với dark mode",
                        Tags = JsonSerializer.Serialize(new[] { "React", "TailwindCSS" }),
                        IsFeatured = true,
                        SortOrder = 2
                    }
                });
            }

            // Seed Skills
            if (!await context.Skills.AnyAsync())
            {
                 await context.Skills.AddRangeAsync(new[]
                        {
                new Skill { Id = Guid.NewGuid(), Name = "React", Category = "Frontend", SortOrder = 1 },
                new Skill { Id = Guid.NewGuid(), Name = "TypeScript", Category = "Frontend", SortOrder = 2 },
                new Skill { Id = Guid.NewGuid(), Name = "TailwindCSS", Category = "Frontend", SortOrder = 3 },
                new Skill { Id = Guid.NewGuid(), Name = ".NET Core", Category = "Backend", SortOrder = 1 },
                new Skill { Id = Guid.NewGuid(), Name = "C#", Category = "Backend", SortOrder = 2 },
                new Skill { Id = Guid.NewGuid(), Name = "SQL Server", Category = "Database", SortOrder = 1 },
                new Skill { Id = Guid.NewGuid(), Name = "Docker", Category = "DevOps", SortOrder = 1 },
            });
                    }

                    // Seed Experiences
                    if (!await context.Experiences.AnyAsync())
                    {
                        await context.Experiences.AddAsync(new Experience
                        {
                            Id = Guid.NewGuid(),
                            Title = "Full Stack Developer",
                            Company = "Tech Company",
                            Period = "2023 - Present",
                            Location = "Hà Nội",
                            Description = JsonSerializer.Serialize(new[]
                            {
                    "Xây dựng REST API với .NET 8 Clean Architecture",
                    "Phát triển FE với React + TypeScript",
                    "Triển khai CI/CD với Docker"
                }),
                            IsCurrent = true,
                            SortOrder = 1
                        });
            }
            // Seed Categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
            {
                new() { Id = Guid.NewGuid(), Name = "Công nghệ", Slug = "cong-nghe", SortOrder = 1 },
                new() { Id = Guid.NewGuid(), Name = "Lập trình", Slug = "lap-trinh", SortOrder = 2 },
                new() { Id = Guid.NewGuid(), Name = "Tin tức", Slug = "tin-tuc", SortOrder = 3 },
                new() { Id = Guid.NewGuid(), Name = "Cuộc sống", Slug = "cuoc-song", SortOrder = 4 },
            };

                // Category con — Lập trình → C#, React
                var parentId = categories[1].Id;
                categories.AddRange(new[]
                {
                new Category { Id = Guid.NewGuid(), Name = "C#", Slug = "csharp", ParentId = parentId, SortOrder = 1 },
                new Category { Id = Guid.NewGuid(), Name = "React", Slug = "react", ParentId = parentId, SortOrder = 2 },
            });

                await context.Categories.AddRangeAsync(categories);
            }

            // Seed Tags
            if (!await context.Tags.AnyAsync())
            {
                var tags = new List<Tag>
            {
                new() { Id = Guid.NewGuid(), Name = "dotnet", Slug = "dotnet" },
                new() { Id = Guid.NewGuid(), Name = "react", Slug = "react" },
                new() { Id = Guid.NewGuid(), Name = "cleanarchitecture", Slug = "cleanarchitecture" },
                new() { Id = Guid.NewGuid(), Name = "cqrs", Slug = "cqrs" },
                new() { Id = Guid.NewGuid(), Name = "efcore", Slug = "efcore" },
            };
                await context.Tags.AddRangeAsync(tags);
            }

            await context.SaveChangesAsync();
        }
    }
}
