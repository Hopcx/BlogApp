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
    /// Định nghĩa các phương thức truy vấn dữ liệu liên quan đến User,
    /// mở rộng từ IBaseRepository.
    /// </summary>
    public interface IUserRepository : IBaseRepository<User>
    {
        /// <summary>
        /// Lấy thông tin người dùng theo email.
        /// </summary>
        /// <param name="email">Địa chỉ email của người dùng.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng User nếu tồn tại, ngược lại null.</returns>
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

        /// <summary>
        /// Lấy thông tin người dùng theo username.
        /// </summary>
        /// <param name="username">Tên đăng nhập.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng User nếu tồn tại, ngược lại null.</returns>
        Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);

        /// <summary>
        /// Kiểm tra email đã tồn tại trong hệ thống hay chưa.
        /// </summary>
        /// <param name="email">Địa chỉ email cần kiểm tra.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>True nếu email đã tồn tại, ngược lại False.</returns>
        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    }
}
