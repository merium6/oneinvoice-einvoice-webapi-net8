using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;


public class InvoiceResponseErrorConfiguration : IEntityTypeConfiguration<InvoiceResponseError>
{
    public void Configure(EntityTypeBuilder<InvoiceResponseError> builder)
    {
        // Define the schema and table name
        builder.ToTable("InvoiceResponseErrors", "InvoiceResponse");  // "invoiceresponse" is the schema

        // Set the primary key for the InvoiceResponseError entity
        builder.HasKey(ire => ire.Id);  // Defining 'Id' as the primary key

        // Configure properties for the entity
        builder.Property(ire => ire.ErrorCode)
            .HasMaxLength(50)  // Set max length for ErrorCode
            .IsRequired();     // ErrorCode is required

        builder.Property(ire => ire.ErrorMessage)
            .IsRequired()      // ErrorMessage is required
            .HasColumnType("TEXT"); // ErrorMessage as a long text field

        builder.Property(ire => ire.ErrorMessageMS)
            .HasColumnType("TEXT")   // ErrorMessageMS as a long text field
            .IsRequired(false);      // Nullable field

        builder.Property(ire => ire.PropertyName)
            .HasMaxLength(255)       // Set max length for PropertyName
            .IsRequired(false);      // Nullable field

        builder.Property(ire => ire.PropertyPath)
            .HasMaxLength(255)       // Set max length for PropertyPath
            .IsRequired(false);      // Nullable field

        builder.Property(ire => ire.Target)
            .HasMaxLength(255)       // Set max length for Target
            .IsRequired(false);      // Nullable field

        // Configure self-referencing foreign key for ParentErrorId (nested errors)
        builder.HasOne(ire => ire.ParentError) // Navigation property to the ParentError (self-referencing)
                .WithMany()    // No reverse navigation property in this case
                .HasForeignKey(ire => ire.ParentErrorId)  // Foreign key to the ParentErrorId
                .OnDelete(DeleteBehavior.NoAction); // Prevent cascading delete to avoid conflicts


        // Configure optional ParentErrorId field
        builder.Property(ire => ire.ParentErrorId)
            .IsRequired(false);  // ParentErrorId is optional
    }
}