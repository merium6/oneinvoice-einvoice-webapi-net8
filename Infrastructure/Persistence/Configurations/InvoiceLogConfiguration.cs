using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Persistence.Migrations;

namespace Infrastructure.Persistence.Configurations;

public class InvoiceLogConfiguration : BaseEntityConfiguration<InvoiceLog>
{
    public override void Configure(EntityTypeBuilder<InvoiceLog> builder)
    {
        builder.ToTable("InvoiceLogs", "Logs");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.InvoiceId)
            .HasMaxLength(10);

        builder.Property(b => b.UuId)
            .HasMaxLength(10);

        builder.Property(i => i.MethodName)
        .IsRequired()
        .HasMaxLength(300);

        builder.Property(b => b.Message)
            .IsRequired()
            .HasMaxLength(300);
       builder.Property(b => b.InnerException)
            .HasMaxLength(300);
        
       builder.Property(b => b.StackTrace)
           .HasMaxLength(300);

        builder.Property(b => b.CreatedDateTime)
            .IsRequired();

        builder.Property(b => b.ExceptionDetail)
            .HasMaxLength(500);


    }
}

