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
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Content).IsRequired().HasMaxLength(2000);
            builder.Property(x => x.ClientName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ClientTitle).HasMaxLength(200);
            builder.Property(x => x.ClientCompany).HasMaxLength(200);
            builder.Property(x => x.Rating).HasDefaultValue(5);
        }
    }
}
