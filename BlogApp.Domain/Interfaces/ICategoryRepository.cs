using BlogApp.Domain.Common;
using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    /// <summary>
    /// Định nghĩa các phương thức truy vấn dữ liệu liên quan đến Category,
    /// mở rộng từ IBaseRepository.
    /// </summary>
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        /// <summary>
        /// Lấy danh mục theo slug.
        /// </summary>
        /// <param name="slug">Đường dẫn thân thiện (slug) của danh mục.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng Category nếu tồn tại, ngược lại null.</returns>
        Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);

        /// <summary>
        /// Lấy danh sách danh mục gốc kèm theo các danh mục con.
        /// </summary>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Danh sách Category cấp gốc bao gồm các danh mục con.</returns>
        Task<IEnumerable<Category>> GetRootsWithChildrenAsync(CancellationToken ct = default);
    }
}
