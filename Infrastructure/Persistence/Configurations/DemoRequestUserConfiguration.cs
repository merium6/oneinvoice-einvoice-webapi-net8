using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class DemoRequestUserConfiguration : CommonEntityConfiguration<DemoRequestUser>
    {
        public void Configure(EntityTypeBuilder<DemoRequestUser> builder)
        {
            builder.ToTable("DemoRequestUser", "RequestUser");  // "RequestUser" is the schema

            builder.HasKey(ad => ad.Id);

            builder.Property(ad => ad.FullName)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(ad => ad.UserRole)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(ad => ad.PhoneNo)
                .IsRequired(false)
                .HasMaxLength(30);

            builder.Property(ad => ad.OfficalEmail)
                .IsRequired()
                .HasMaxLength(40);
            builder.Property(ad => ad.Help)
               .IsRequired()
               .HasMaxLength(50);


            builder.Property(ad => ad.CountryName)
              .IsRequired()
              .HasMaxLength(30);

            builder.Property(ad => ad.CompanyName)
              .IsRequired()
              .HasMaxLength(30);

            builder.Property(ad => ad.DemoDateTime)
             .HasMaxLength(30);
        }
    }
}
