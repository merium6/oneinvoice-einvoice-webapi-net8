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

public class CompanyConfiguration : BaseEntityConfiguration<Company>
{
    public override void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.SupplierName)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(c => c.SupplierRegistrationNumber).IsRequired()
            .HasMaxLength(30);

        builder.Property(c => c.SupplierTIN).IsRequired()
            .HasMaxLength(14);

        builder.Property(c => c.SupplierTourismTaxNumber).IsRequired()
            .HasMaxLength(17);

        builder.Property(c => c.SupplierSSTNumber).IsRequired()
            .HasMaxLength(35);
           
        builder.Property(c => c.SupplierEmail)  
            .HasMaxLength(320);

        //builder.Property(c => c.SupplierAddress)
        //    .IsRequired()
        //    .HasMaxLength(250);

        builder.Property(c => c.SupplierBusinessActivity)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(c => c.SupplierContactNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(c => c.SecretId)
            .IsRequired()
            .HasMaxLength(155);

        builder.Property(c => c.ClientId) 
            .IsRequired()
            .HasMaxLength(155);

        //// Foreign Key for MSIC Code
        //builder.HasOne(c => c.MSICCode)
        //    .WithMany(m => m.Companies)
        //    .HasForeignKey(c => c.MSICCodeId)
        //    .OnDelete(DeleteBehavior.Restrict); // Ensuring business codes cannot be deleted if in use

    }
}