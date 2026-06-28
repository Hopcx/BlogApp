using BlogApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users => Set<User>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<PostComment> PostComments => Set<PostComment>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<PostTag> PostTags => Set<PostTag>();
        public DbSet<PostCategory> PostCategories => Set<PostCategory>();
        public DbSet<PostMeta> PostMetas => Set<PostMeta>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Experience> Experiences => Set<Experience>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Certification> Certifications => Set<Certification>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<AboutInfo> AboutInfos => Set<AboutInfo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //if (!optionsBuilder.IsConfigured) return;
            //optionsBuilder.UseSqlServer(o => o.UseCompatibilityLevel(110)); chỉ bật khi sử dụng SQL Server có version 2012 trở xuống, nếu dùng SQL Server 2014 trở lên thì không cần
        }
    }

}
