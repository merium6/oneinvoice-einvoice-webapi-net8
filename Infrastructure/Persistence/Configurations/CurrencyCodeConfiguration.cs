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
    public class CurrencyCodeConfiguration : BaseEntityConfiguration<CurrencyCode>
    {
        public override void Configure(EntityTypeBuilder<CurrencyCode> builder)
        {
            // Assign schema "GeneralSettings" to the CurrencyCode table
            builder.ToTable("CurrencyCodes", "GeneralSettings");  // "CurrencyCodes" is the table name, "GeneralSettings" is the schema name

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Symbol)
                .HasMaxLength(5);
            //base.Configure(builder);
        }
    }
}
