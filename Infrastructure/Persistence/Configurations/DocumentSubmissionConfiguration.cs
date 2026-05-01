using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Persistence.Configurations.Common;

namespace Infrastructure.Persistence.Configurations;
public class DocumentSubmissionConfiguration :  BaseEntityConfiguration<DocumentSubmission>
{
    public void Configure(EntityTypeBuilder<DocumentSubmission> builder)
    {
        // Call the base class configuration to apply common properties
        base.Configure(builder);

        builder.ToTable("DocumentSubmissions", "InvoiceResponse");  // "invoiceresponse" is the schema

        builder.HasKey(ds => ds.Id);

        builder.Property(ds => ds.SubmissionUID)
            .IsRequired()
            .HasMaxLength(50); // You can adjust the max length as needed

        builder.Property(ds => ds.SubmissionDate)
            .IsRequired();

        builder.Property(ds => ds.Status)
            .IsRequired()
            .HasMaxLength(20); // You can adjust this based on possible status values

        builder.Property(ds => ds.DocumentCount)
            .IsRequired();

        builder.Property(ds => ds.DateTimeReceived)
            .IsRequired(false); // Nullable DateTime

        builder.Property(ds => ds.DateTimeValidated)
            .IsRequired(false); // Nullable DateTime

        builder.Property(ds => ds.CreatedByUserId)
            .HasMaxLength(50) // Adjust length as needed
            .IsRequired(false); // Nullable string

        builder.Property(ds => ds.ErrorMessage)
            .HasMaxLength(500) // Adjust length as needed
            .IsRequired(false); // Nullable string

        //// Foreign Key Configuration
        //builder.HasOne(ds => ds.Invoice)
        //    .WithMany() // Assuming no navigation property on Invoice
        //    .HasForeignKey(ds => ds.InvoiceId)
        //    .OnDelete(DeleteBehavior.Restrict); // You can adjust delete behavior based on your requirement

        //// Navigation Property Configurations
        //builder.HasMany(ds => ds.AcceptedDocuments)
        //    .WithOne()
        //    .HasForeignKey(ad => ad.DocumentSubmissionId) // Assuming foreign key in AcceptedDocument
        //    .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior as needed

        //builder.HasMany(ds => ds.RejectedDocuments)
        //    .WithOne()
        //    .HasForeignKey(rd => rd.DocumentSubmissionId) // Assuming foreign key in RejectedDocument
        //    .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior as needed

        //builder.HasMany(ds => ds.DocumentDetails)
        //    .WithOne()
        //    .HasForeignKey(dd => dd.DocumentSubmissionId) // Assuming foreign key in DocumentDetail
        //    .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior as needed
    }
}