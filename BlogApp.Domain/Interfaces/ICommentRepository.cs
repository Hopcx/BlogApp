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
    /// Định nghĩa các phương thức truy vấn dữ liệu liên quan đến PostComment,
    /// mở rộng từ IBaseRepository.
    /// </summary>
    public interface ICommentRepository : IBaseRepository<PostComment>
    {
        /// <summary>
        /// Lấy danh sách bình luận theo PostId.
        /// </summary>
        /// <param name="postId">Id của bài viết.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Danh sách PostComment thuộc bài viết.</returns>
        Task<IEnumerable<PostComment>> GetByPostIdAsync(Guid postId, CancellationToken ct = default);
    }
}
