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
    public class ExperienceRepository : BaseRepository<Experience>, IExperienceRepository
    {
        public ExperienceRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Experience>> GetAllOrderedAsync(CancellationToken ct = default)
            => await _dbSet
                .OrderBy(e => e.SortOrder)
                .ToListAsync(ct);
    }
}
