using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations;
public class DocumentDetailConfiguration : BaseEntityConfiguration<DocumentDetail>
{
    public override void Configure(EntityTypeBuilder<DocumentDetail> builder)
    {
        // Call the base class configuration to apply common properties
        base.Configure(builder);

        builder.ToTable("DocumentDetails", "InvoiceResponse");  // "invoiceresponse" is the schema

        builder.Property(dd => dd.Uuid)
            .IsRequired()
            .HasMaxLength(50); // Adjust max length as needed

        builder.Property(dd => dd.SubmissionUID)
            .HasMaxLength(50)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.InternalId)
            .HasMaxLength(50)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.TypeName)
            .IsRequired()
            .HasMaxLength(100); // Adjust as needed

        builder.Property(dd => dd.TypeVersionName)
            .HasMaxLength(50)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.IssuerTin)
            .IsRequired()
            .HasMaxLength(20); // Adjust length as needed

        builder.Property(dd => dd.IssuerName)
            .IsRequired()
            .HasMaxLength(150); // Adjust length as needed

        builder.Property(dd => dd.ReceiverId)
            .HasMaxLength(50)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.ReceiverName)
            .HasMaxLength(150)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.DateTimeIssued)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.DateTimeReceived)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.DateTimeValidated)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.TotalExcludingTax)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(dd => dd.TotalDiscount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(dd => dd.TotalNetAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(dd => dd.TotalPayableAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(dd => dd.Status)
            .IsRequired()
            .HasMaxLength(50); // Adjust max length as needed

        builder.Property(dd => dd.CancelDateTime)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.RejectRequestDateTime)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.DocumentStatusReason)
            .HasMaxLength(500)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.CreatedByUserId)
            .HasMaxLength(50)
            .IsRequired(false); // Nullable field

        builder.Property(dd => dd.DocumentValidationResultStatus)
            .IsRequired()
            .HasMaxLength(50);
        //// Configure the DocumentValidationResults relationship (if needed)
        //builder.HasMany(dd => dd.DocumentValidationResults)
        //    .WithOne()
        //    .HasForeignKey(dvr => dvr.DocumentDetailId)  // Assuming DocumentValidationResult has a reference to DocumentDetail
        //    .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior based on business logic
    }
}
