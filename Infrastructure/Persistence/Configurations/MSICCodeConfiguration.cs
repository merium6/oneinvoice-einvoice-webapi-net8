using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;

public class MSICCodeConfiguration : BaseEntityConfiguration<MSICCode>
{
    public override void Configure(EntityTypeBuilder<MSICCode> builder)
    {
        // Assign schema "GeneralSettings" to the MSICCodes table
        builder.ToTable("MSICCodes", "GeneralSettings");  // "MSICCodes" is the table name, "GeneralSettings" is the schema name

        base.Configure(builder);

        builder.ToTable("MSICCodes");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(m => m.Description)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasOne(m => m.Category)
            .WithMany(c => c.MSICCodes)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
