using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;

public class MSICCategoryConfiguration : BaseEntityConfiguration<MSICCategory>
{
    public override void Configure(EntityTypeBuilder<MSICCategory> builder)
    {
        // Assign schema "GeneralSettings" to the MSICCategories table
        builder.ToTable("MSICCategories", "GeneralSettings");  // "MSICCategories" is the table name, "GeneralSettings" is the schema name

        base.Configure(builder);

        builder.ToTable("MSICCategories");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Code)
            .IsRequired()
            .HasMaxLength(5);

        builder.Property(m => m.Description)
            .IsRequired()
            .HasMaxLength(255);
    }
}
