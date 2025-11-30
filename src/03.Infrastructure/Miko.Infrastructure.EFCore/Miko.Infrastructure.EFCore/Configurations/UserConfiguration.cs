using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Miko.Domain.Core.UserAgg.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Infrastructure.EFCore.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users").HasKey(u => u.Id);

            //builder.Property(u => u.UserName)
            //   .HasMaxLength(100)
            //   .IsRequired(true);

            //builder.Property(u => u.Password)
            //    .HasMaxLength(100)
            //    .IsRequired(true);
        }
    }
}
