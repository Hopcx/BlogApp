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
    /// Cài đặt repository cho User, kế thừa từ BaseRepository,
    /// cung cấp các phương thức truy vấn đặc thù theo email và username.
    /// </summary>
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        /// <summary>
        /// Khởi tạo UserRepository với DbContext.
        /// </summary>
        /// <param name="context">DbContext của ứng dụng.</param>
        public UserRepository(ApplicationDbContext context) : base(context) { }

        /// <summary>
        /// Lấy người dùng theo email.
        /// </summary>
        /// <param name="email">Địa chỉ email.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng User nếu tồn tại, ngược lại null.</returns>
        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
            => await _dbSet.FirstOrDefaultAsync(u => u.Email == email, ct);

        /// <summary>
        /// Lấy người dùng theo username.
        /// </summary>
        /// <param name="username">Tên đăng nhập.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Đối tượng User nếu tồn tại, ngược lại null.</returns>
        public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
            => await _dbSet.FirstOrDefaultAsync(u => u.Username == username, ct);

        /// <summary>
        /// Kiểm tra email đã tồn tại hay chưa.
        /// </summary>
        /// <param name="email">Địa chỉ email cần kiểm tra.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>True nếu email đã tồn tại, ngược lại False.</returns>
        public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
            => await _dbSet.AnyAsync(u => u.Email == email, ct);
    }
}
