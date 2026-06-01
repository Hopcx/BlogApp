using BlogApp.Application.Common.Interfaces;
using BlogApp.Domain.Interfaces;
using BlogApp.Infrastructure.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IUserRepository Users { get; }
        public IPostRepository Posts { get; }
        public ICommentRepository Comments { get; }
        public ICategoryRepository Categories { get; }
        public ITagRepository Tags { get; }

        public IProjectRepository Projects { get; }
        public IExperienceRepository Experiences { get; }
        public ISkillRepository Skills { get; }
        public ICertificationRepository Certifications { get; }
        public IReviewRepository Reviews { get; }
        public IAboutRepository About { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            Posts = new PostRepository(context);
            Comments = new CommentRepository(context);
            Categories = new CategoryRepository(context);
            Tags = new TagRepository(context);
            Projects = new ProjectRepository(context);
            Experiences = new ExperienceRepository(context);
            Skills = new SkillRepository(context);
            Certifications = new CertificationRepository(context);
            Reviews = new ReviewRepository(context);
            About = new AboutRepository(context);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
            => await _context.SaveChangesAsync(ct);

        public void Dispose() => _context.Dispose();
    }
}
