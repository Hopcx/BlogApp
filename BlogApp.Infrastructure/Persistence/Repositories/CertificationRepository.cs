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
    public class CertificationRepository : BaseRepository<Certification>, ICertificationRepository
    {
        public CertificationRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Certification>> GetAllOrderedAsync(CancellationToken ct = default)
            => await _dbSet
                .OrderBy(c => c.SortOrder)
                .ThenByDescending(c => c.IssuedAt)
                .ToListAsync(ct);
    }
}
