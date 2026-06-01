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
    public class SkillRepository : BaseRepository<Skill>, ISkillRepository
    {
        public SkillRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Skill>> GetByCategoryAsync(
            string category, CancellationToken ct = default)
            => await _dbSet
                .Where(s => s.Category == category)
                .OrderBy(s => s.SortOrder)
                .ToListAsync(ct);

        public async Task<IEnumerable<Skill>> GetAllOrderedAsync(CancellationToken ct = default)
            => await _dbSet
                .OrderBy(s => s.Category)
                .ThenBy(s => s.SortOrder)
                .ToListAsync(ct);

        public async Task<IEnumerable<string>> GetCategoriesAsync(CancellationToken ct = default)
            => await _dbSet
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync(ct);
    }
}
