using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class AddressConfiguration : BaseEntityConfiguration<Address>
    {
        public override void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Address1)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(a => a.Address2)
                .HasMaxLength(150);

            builder.Property(a => a.Address3)
                .HasMaxLength(150);

            builder.Property(a => a.PostalZone)
                .HasMaxLength(50);

            builder.Property(a => a.CityName)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(a => a.State)
                .WithMany()
                .HasForeignKey(a => a.StateId)
                .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);


            builder.HasOne(a => a.Country)
                .WithMany()
                .HasForeignKey(a => a.CountryId)
                .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
            //base.Configure(builder);
        }
    }
}
