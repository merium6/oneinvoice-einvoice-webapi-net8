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
    public class TaxTypeConfiguration : BaseEntityConfiguration<TaxType>
    {
        public override void Configure(EntityTypeBuilder<TaxType> builder)
        {
            // Assign schema "GeneralSettings" to the TaxType table
            builder.ToTable("TaxTypes", "GeneralSettings");  // "TaxTypes" is the table name, "GeneralSettings" is the schema name

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Code)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Description)
                .HasMaxLength(250);

            builder.Property(t => t.Rate)
                .IsRequired(false)
                .HasPrecision(18, 4);
            //base.Configure(builder);
        }
    }
}
