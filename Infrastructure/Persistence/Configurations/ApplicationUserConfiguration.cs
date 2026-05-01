using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // Configure Designation
        builder.Property(u => u.Designation)
               .HasMaxLength(100);
        // Configure Salt (16 bytes)
        builder.Property(u => u.Salt)
               .IsRequired()
               .HasColumnType("VARBINARY(16)"); // Matches 128-bit (16 bytes)

        // Configure CipherHeader (adjust size if needed)
        builder.Property(u => u.CipherHeader)
               .HasMaxLength(255); // Ensure enough space for metadata

     

        //builder.HasMany(u => u.UserCompanies)
        //      .WithOne(uc => uc.User)
        //      .HasForeignKey(uc => uc.UserId)
        //      .OnDelete(DeleteBehavior.Cascade);
    }
}
