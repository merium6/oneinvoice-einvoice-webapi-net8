using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Persistence.Configurations.Common;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations;
public class AcceptedDocumentConfiguration : BaseEntityConfiguration<AcceptedDocument>
{
    public void Configure(EntityTypeBuilder<AcceptedDocument> builder)
    {
        builder.ToTable("AcceptedDocuments", "InvoiceResponse");  // "invoiceresponse" is the schema

        builder.HasKey(ad => ad.Id);

        builder.Property(ad => ad.Uuid)
            .IsRequired()
            .HasMaxLength(50); // You can adjust the max length based on your needs

        builder.Property(ad => ad.InvoiceCodeNumber)
            .HasMaxLength(50) // Adjust the length based on your data
            .IsRequired(false); // Nullable field

        builder.Property(ad => ad.DateTimeIssued)
            .IsRequired(false); // Nullable DateTime

        builder.Property(ad => ad.DateTimeReceived)
            .IsRequired(false); // Nullable DateTime

        builder.Property(ad => ad.Status)
            .IsRequired()
            .HasMaxLength(20); // Adjust max length based on possible status values

        // Foreign Key Configuration
        builder.HasOne(ad => ad.DocumentSubmission)
            .WithMany(ds => ds.AcceptedDocuments) // Assuming the navigation in DocumentSubmission is a collection
            .HasForeignKey(ad => ad.DocumentSubmissionId) // Change to DocumentSubmissionId
            .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior if necessary
    }
}
