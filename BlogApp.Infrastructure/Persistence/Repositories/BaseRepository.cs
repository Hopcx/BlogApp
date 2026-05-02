using BlogApp.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Cài đặt repository cơ bản cho các thực thể, cung cấp các thao tác CRUD chung,
    /// sử dụng Entity Framework Core.
    /// </summary>
    /// <typeparam name="T">Kiểu thực thể.</typeparam>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        /// <summary>
        /// DbContext của ứng dụng.
        /// </summary>
        protected readonly ApplicationDbContext _context;

        /// <summary>
        /// DbSet tương ứng với thực thể T.
        /// </summary>
        protected readonly DbSet<T> _dbSet;

        /// <summary>
        /// Khởi tạo BaseRepository với DbContext.
        /// </summary>
        /// <param name="context">DbContext của ứng dụng.</param>
        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        /// <summary>
        /// Lấy thực thể theo Id.
        /// </summary>
        /// <param name="id">Id của thực thể.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Thực thể nếu tồn tại, ngược lại null.</returns>
        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _dbSet.FindAsync(new object[] { id }, ct);

        /// <summary>
        /// Lấy tất cả thực thể.
        /// </summary>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Danh sách thực thể.</returns>
        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
            => await _dbSet.ToListAsync(ct);

        /// <summary>
        /// Thêm mới một thực thể.
        /// </summary>
        /// <param name="entity">Thực thể cần thêm.</param>
        /// <param name="ct">Token huỷ tác vụ.</param>
        public async Task AddAsync(T entity, CancellationToken ct = default)
            => await _dbSet.AddAsync(entity, ct);

        /// <summary>
        /// Cập nhật thực thể.
        /// </summary>
        /// <param name="entity">Thực thể cần cập nhật.</param>
        public void Update(T entity)
            => _dbSet.Update(entity);

        /// <summary>
        /// Xoá thực thể.
        /// </summary>
        /// <param name="entity">Thực thể cần xoá.</param>
        public void Delete(T entity)
            => _dbSet.Remove(entity);
    }
}
