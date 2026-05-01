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
    public class EInvoiceTypeConfiguration : BaseEntityConfiguration<EInvoiceType>
    {
        public override void Configure(EntityTypeBuilder<EInvoiceType> builder)
        {
            // Assign schema "GeneralSettings" to the EInvoiceTypes table
            builder.ToTable("EInvoiceTypes", "GeneralSettings");  // "EInvoiceTypes" is the table name, "GeneralSettings" is the schema name

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.Description)
                .HasMaxLength(250);
            //base.Configure(builder);
        }
    }
}
