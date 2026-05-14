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
    /// <summary>
    /// Cài đặt repository cho Post, kế thừa từ BaseRepository,
    /// cung cấp các phương thức truy vấn theo slug, phân trang và kiểm tra slug.
    /// </summary>
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        /// <summary>
        /// Khởi tạo PostRepository với DbContext.
        /// </summary>
        /// <param name="context">DbContext của ứng dụng.</param>
        public PostRepository(ApplicationDbContext context) : base(context) { }

        /// <summary>
        /// Lấy bài viết theo slug, bao gồm Author, Categories và Tags.
        /// </summary>
        /// <param name="slug">Đường dẫn thân thiện (slug) của bài viết.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng Post nếu tồn tại, ngược lại null.</returns>
        public async Task<Post?> GetBySlugAsync(string slug, CancellationToken ct = default)
            => await _dbSet
                .Include(p => p.Author)
                .Include(p => p.PostCategories).ThenInclude(pc => pc.Category)
                .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
                .FirstOrDefaultAsync(p => p.Slug == slug, ct);

        /// <summary>
        /// Lấy danh sách bài viết có phân trang, bao gồm Author, Categories và Tags,
        /// hỗ trợ lọc theo trạng thái.
        /// </summary>
        /// <param name="page">Số trang.</param>
        /// <param name="pageSize">Số lượng bản ghi mỗi trang.</param>
        /// <param name="status">Trạng thái bài viết (tuỳ chọn).</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>
        /// Tuple gồm:
        /// - Items: danh sách bài viết trong trang hiện tại.
        /// - Total: tổng số bài viết thỏa điều kiện.
        /// </returns>
        public async Task<(IEnumerable<Post> Items, int Total)> GetPagedAsync(
            int page, int pageSize,
            string? status = null,
            string? search = null,
            Guid? categoryId = null,
            string? tag = null,
            Guid? authorId = null,
            CancellationToken ct = default)
        {
            var query = _dbSet
                .Include(p => p.Author)
                .Include(p => p.PostCategories).ThenInclude(pc => pc.Category)
                .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
                .AsQueryable();

            // Filter status
            if (!string.IsNullOrEmpty(status))
                query = query.Where(p => p.Status == status);

            // Filter search — tìm theo title hoặc excerpt
            if (!string.IsNullOrEmpty(search))
                query = query.Where(p =>
                    p.Title.Contains(search) ||
                    (p.Excerpt != null && p.Excerpt.Contains(search)));

            // Filter category
            if (categoryId.HasValue)
                query = query.Where(p =>
                    p.PostCategories.Any(pc => pc.CategoryId == categoryId.Value));

            // Filter tag
            if (!string.IsNullOrEmpty(tag))
                query = query.Where(p =>
                    p.PostTags.Any(pt => pt.Tag.Slug == tag));
            if (authorId.HasValue)
                query = query.Where(p => p.AuthorId == authorId.Value);
            var total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        /// <summary>
        /// Kiểm tra slug bài viết đã tồn tại hay chưa.
        /// </summary>
        /// <param name="slug">Slug cần kiểm tra.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>True nếu slug đã tồn tại, ngược lại False.</returns>
        public async Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default)
            => await _dbSet.AnyAsync(p => p.Slug == slug, ct);
    }
}
