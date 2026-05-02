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
    public class CommentRepository : BaseRepository<PostComment>, ICommentRepository
    {
        public CommentRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<PostComment>> GetByPostIdAsync(Guid postId, CancellationToken ct = default)
            => await _dbSet
                .Include(c => c.Author)
                .Include(c => c.Replies).ThenInclude(r => r.Author)
                .Where(c => c.PostId == postId && c.ParentId == null) // chỉ lấy root comments
                .OrderBy(c => c.CreatedAt)
                .ToListAsync(ct);
    }
}
