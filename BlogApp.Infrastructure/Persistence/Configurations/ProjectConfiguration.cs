using BlogApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure.Persistence.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(300);
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.Tags).HasMaxLength(1000);
            builder.Property(x => x.ImageUrl).HasMaxLength(500);
            builder.Property(x => x.LiveUrl).HasMaxLength(500);
            builder.Property(x => x.GithubUrl).HasMaxLength(500);
        }
    }
}
