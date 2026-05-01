using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations
{
    public class ContactUsConfiguration : CommonEntityConfiguration<ContactUs>
    {
        public override void Configure(EntityTypeBuilder<ContactUs> builder)
        {
            builder.ToTable("ContactUs", "RequestUser");  // "RequestUser" is the schema

            builder.HasKey(ad => ad.Id);

            builder.Property(ad => ad.FirstName)
                .IsRequired()
                .HasMaxLength(30); 

            builder.Property(ad => ad.LastName)
                .HasMaxLength(30) 
                .IsRequired(); 

            builder.Property(ad => ad.PhoneNumber)
                .IsRequired(false)
                .HasMaxLength(30); 

            builder.Property(ad => ad.Email)
                .IsRequired()
                .HasMaxLength(30);

          
        }
    }
}
