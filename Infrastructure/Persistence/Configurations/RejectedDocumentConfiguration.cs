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
public class RejectedDocumentConfiguration : BaseEntityConfiguration<RejectedDocument>
{
    public override void Configure(EntityTypeBuilder<RejectedDocument> builder)
    {
        // Define the schema and table name
        builder.ToTable("RejectedDocuments", "invoiceresponse");  // "invoiceresponse" is the schema

        // Configure properties for the entity
        builder.Property(rd => rd.InvoiceCodeNumber)
            .HasMaxLength(50)  // Adjust max length as needed
            .IsRequired(false);  // Nullable field

        builder.Property(rd => rd.DateTimeReceived)
            .IsRequired(false);  // Nullable DateTime

        builder.Property(rd => rd.DateTimeRejected)
            .IsRequired(false);  // Nullable DateTime

        // Configure foreign key for DocumentSubmission relationship
        builder.HasOne(rd => rd.DocumentSubmission)
            .WithMany(ds => ds.RejectedDocuments)  // Assuming DocumentSubmission has a collection of RejectedDocuments
            .HasForeignKey(rd => rd.DocumentSubmissionId)  // Change to DocumentSubmissionId
            .OnDelete(DeleteBehavior.Cascade);  // Adjust delete behavior if necessary

        // Configure foreign key relationship with InvoiceResponseError
        builder.HasOne(rd => rd.ErrorDetails)
            .WithMany()  // No need for a reverse navigation property in InvoiceResponseError
            .HasForeignKey(rd => rd.ErrorId)  // Foreign key in RejectedDocument referencing InvoiceResponseError
            .OnDelete(DeleteBehavior.SetNull);  // Set ErrorId to null if related error is deleted
    }
}
