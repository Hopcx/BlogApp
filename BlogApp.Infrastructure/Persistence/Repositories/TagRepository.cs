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
    public class TagRepository : BaseRepository<Tag>, ITagRepository
    {
        public TagRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Tag?> GetBySlugAsync(string slug, CancellationToken ct = default)
            => await _dbSet.FirstOrDefaultAsync(t => t.Slug == slug, ct);

        public async Task<IEnumerable<Tag>> GetByNamesAsync(IEnumerable<string> names, CancellationToken ct = default)
            => await _dbSet.Where(t => names.Contains(t.Name)).ToListAsync(ct);
    }
}
