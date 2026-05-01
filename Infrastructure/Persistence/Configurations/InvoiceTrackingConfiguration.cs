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

public class InvoiceTrackingConfiguration : BaseEntityConfiguration<InvoiceTracking>
{
    public override void Configure(EntityTypeBuilder<InvoiceTracking> builder)
    {
        builder.ToTable("InvoiceTrackings", "InvoiceResponse");  // "invoice" is the schema

        builder.HasKey(i => i.Id);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Uuid)
          .HasMaxLength(100)
          .IsRequired(false);

        builder.Property(dd => dd.SubmissionUid)
            .HasMaxLength(50)
            .IsRequired(false); // Nullable field

        builder.Property(i => i.InvoiceLhdnStatus)
            .HasMaxLength(50)
            .IsRequired(false);
    }
}
