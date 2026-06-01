using BlogApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Common.Interfaces
{
    /// <summary>
    /// Định nghĩa Unit of Work, cung cấp điểm truy cập tập trung tới các repository
    /// và quản lý việc lưu thay đổi xuống database.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Repository thao tác với User.
        /// </summary>
        IUserRepository Users { get; }

        /// <summary>
        /// Repository thao tác với Post.
        /// </summary>
        IPostRepository Posts { get; }

        /// <summary>
        /// Repository thao tác với Comment.
        /// </summary>
        ICommentRepository Comments { get; }

        /// <summary>
        /// Repository thao tác với Category.
        /// </summary>
        ICategoryRepository Categories { get; }

        /// <summary>
        /// Repository thao tác với Tag.
        /// </summary>
        ITagRepository Tags { get; }

        IProjectRepository Projects { get; }
        IExperienceRepository Experiences { get; }
        ISkillRepository Skills { get; }
        ICertificationRepository Certifications { get; }
        IReviewRepository Reviews { get; }
        IAboutRepository About { get; }

        /// <summary>
        /// Lưu tất cả thay đổi vào database.
        /// </summary>
        /// <param name="ct">Token huỷ tác vụ.</param>
        /// <returns>Số lượng bản ghi bị ảnh hưởng.</returns>
        /// 
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
