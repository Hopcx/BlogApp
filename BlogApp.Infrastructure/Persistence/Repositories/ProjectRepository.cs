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
    public class ProjectRepository : BaseRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Project>> GetFeaturedAsync(CancellationToken ct = default)
            => await _dbSet
                .Where(p => p.IsFeatured)
                .OrderBy(p => p.SortOrder)
                .ToListAsync(ct);

        public async Task<IEnumerable<Project>> GetAllOrderedAsync(CancellationToken ct = default)
            => await _dbSet
                .OrderBy(p => p.SortOrder)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync(ct);
    }
}
