using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;
public class DocumentValidationResultConfiguration : BaseEntityConfiguration<DocumentValidationResult>
{
    public override void Configure(EntityTypeBuilder<DocumentValidationResult> builder)
    {
        builder.ToTable("DocumentValidationResults", "InvoiceResponse");  // "invoiceresponse" is the schema

        // Define the primary key
        builder.HasKey(dvr => dvr.Id);

        //// Configure the DocumentDetailId (foreign key)
        //builder.HasOne(dvr => dvr.DocumentDetail)
        //    .WithMany(dd => dd.DocumentValidationResults)  // Assuming DocumentDetail has a collection of DocumentValidationResults
        //    .HasForeignKey(dvr => dvr.DocumentDetailId)
        //    .OnDelete(DeleteBehavior.Cascade);  // Or set the delete behavior as needed

        //// Configure the one-to-many relationship with ValidationStepResult
        //builder.HasMany(dvr => dvr.ValidationSteps)
        //    .WithOne(vsr => vsr.DocumentValidationResult)
        //    .HasForeignKey(vsr => vsr.DocumentValidationResultId);
    }
}
