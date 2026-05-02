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
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default)
            => await _dbSet.FirstOrDefaultAsync(c => c.Slug == slug, ct);

        public async Task<IEnumerable<Category>> GetRootsWithChildrenAsync(CancellationToken ct = default)
            => await _dbSet
                .Include(c => c.Children)
                .Where(c => c.ParentId == null)
                .OrderBy(c => c.SortOrder)
                .ToListAsync(ct);
    }
}
