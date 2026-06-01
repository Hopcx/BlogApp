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
    public class AboutInfoConfiguration : IEntityTypeConfiguration<AboutInfo>
    {
        public void Configure(EntityTypeBuilder<AboutInfo> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Bio).IsRequired();
            builder.Property(x => x.TitleTags).HasMaxLength(500);
            builder.Property(x => x.Email).HasMaxLength(200);
            builder.Property(x => x.GithubUrl).HasMaxLength(500);
            builder.Property(x => x.LinkedinUrl).HasMaxLength(500);
        }
    }
}
