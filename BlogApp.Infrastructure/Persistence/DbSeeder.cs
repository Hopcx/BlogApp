using BlogApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure.Persistence
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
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
