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
    /// Định nghĩa các phương thức truy vấn dữ liệu liên quan đến Tag,
    /// mở rộng từ IBaseRepository.
    /// </summary>
    public interface ITagRepository : IBaseRepository<Tag>
    {
        /// <summary>
        /// Lấy thẻ theo slug.
        /// </summary>
        /// <param name="slug">Đường dẫn thân thiện (slug) của thẻ.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng Tag nếu tồn tại, ngược lại null.</returns>
        Task<Tag?> GetBySlugAsync(string slug, CancellationToken ct = default);

        /// <summary>
        /// Lấy danh sách thẻ theo danh sách tên.
        /// </summary>
        /// <param name="names">Danh sách tên thẻ.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Danh sách Tag tương ứng với các tên cung cấp.</returns>
        Task<IEnumerable<Tag>> GetByNamesAsync(IEnumerable<string> names, CancellationToken ct = default);
    }
}
