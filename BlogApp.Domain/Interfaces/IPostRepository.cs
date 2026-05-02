using BlogApp.Domain.Common;
using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    public interface IPostRepository : IBaseRepository<Post>
    {
        /// <summary>
        /// Lấy bài viết theo slug.
        /// </summary>
        /// <param name="slug">Đường dẫn thân thiện (slug) của bài viết.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng Post nếu tồn tại, ngược lại null.</returns>
        Task<Post?> GetBySlugAsync(string slug, CancellationToken ct = default);

        /// <summary>
        /// Lấy danh sách bài viết có phân trang, hỗ trợ lọc theo trạng thái.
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
        Task<(IEnumerable<Post> Items, int Total)> GetPagedAsync(
            int page, int pageSize,
            string? status = null,
            CancellationToken ct = default);

        /// <summary>
        /// Kiểm tra slug đã tồn tại trong hệ thống hay chưa.
        /// </summary>
        /// <param name="slug">Slug cần kiểm tra.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>True nếu slug đã tồn tại, ngược lại False.</returns>
        Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default);
    }
}
