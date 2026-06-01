using BlogApp.Domain.Entities;
using BlogApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure.Persistence.Repositories
{
    public class AboutRepository : IAboutRepository
    {
        private readonly ApplicationDbContext _context;

        public AboutRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AboutInfo?> GetAsync(CancellationToken ct = default)
            => await _context.AboutInfos.FirstOrDefaultAsync(ct);

        public async Task UpsertAsync(AboutInfo info, CancellationToken ct = default)
        {
            var existing = await _context.AboutInfos.FirstOrDefaultAsync(ct);
            if (existing == null)
            {
                info.Id = Guid.NewGuid();
                await _context.AboutInfos.AddAsync(info, ct);
            }
            else
            {
                existing.FullName = info.FullName;
                existing.AvatarUrl = info.AvatarUrl;
                existing.Bio = info.Bio;
                existing.TitleTags = info.TitleTags;
                existing.Email = info.Email;
                existing.Phone = info.Phone;
                existing.Location = info.Location;
                existing.GithubUrl = info.GithubUrl;
                existing.LinkedinUrl = info.LinkedinUrl;
                existing.WebsiteUrl = info.WebsiteUrl;
                existing.YearsExperience = info.YearsExperience;
                existing.ProjectsCompleted = info.ProjectsCompleted;
                existing.ClientsSatisfied = info.ClientsSatisfied;
                existing.UpdatedAt = DateTime.UtcNow;
                _context.AboutInfos.Update(existing);
            }
        }
    }
}
