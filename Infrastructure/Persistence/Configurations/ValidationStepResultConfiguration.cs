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
public class ValidationStepResultConfiguration : BaseEntityConfiguration<ValidationStepResult>
{
    public override void Configure(EntityTypeBuilder<ValidationStepResult> builder)
    {
        // Define the schema and table name
        builder.ToTable("ValidationStepResults", "InvoiceResponse");  // "invoiceresponse" is the schema

        // Configure properties for the entity
        builder.Property(vsr => vsr.Name)
            .HasMaxLength(255)  // Set the max length for Name (you can adjust as needed)
            .IsRequired();      // Make Name required

        builder.Property(vsr => vsr.Status)
            .HasMaxLength(50)   // Set the max length for Status (you can adjust as needed)
            .IsRequired();      // Make Status required

    
        //// Configure the foreign key to InvoiceResponseError
        //builder.HasOne(vsr => vsr.Error)
        //    .WithMany()  // No reverse navigation property for Error
        //    .HasForeignKey(vsr => vsr.ErrorId)
        //    .OnDelete(DeleteBehavior.SetNull);  // Optional, adjust as necessary

        //// Configure the foreign key to DocumentValidationResult
        //builder.HasOne(vsr => vsr.DocumentValidationResult)
        //    .WithMany(dvr => dvr.ValidationSteps)
        //    .HasForeignKey(vsr => vsr.DocumentValidationResultId)
        //    .OnDelete(DeleteBehavior.Cascade);  // Or set the delete behavior as needed
    }
}