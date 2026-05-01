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
public class InvoiceLineItemConfiguration : BaseEntityConfiguration<InvoiceLineItem>
{
    public override void Configure(EntityTypeBuilder<InvoiceLineItem> builder)
    {
        builder.ToTable("InvoiceLineItems", "Invoice");  // "invoiceresponse" is the schema

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(i => i.UnitPrice)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.TaxAmount)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.Subtotal)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.TotalExcludingTax)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.Quantity)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.DiscountRate)
            .HasPrecision(5, 2);

        builder.Property(i => i.DiscountAmount)
            .HasColumnType("decimal(18, 2)");;

        builder.Property(i => i.FeeChargeRate)
            .HasPrecision(5, 2);

        builder.Property(i => i.FeeChargeAmount)
            .HasColumnType("decimal(18, 2)");;

        builder.Property(i => i.ProductTariffCode)
            .HasMaxLength(50);

        builder.Property(i => i.AmountExemptedFromTax)
             .HasColumnType("decimal(18, 2)");


        builder.Property(i => i.TaxRate)
             .HasColumnType("decimal(18, 2)");

        //// Foreign Key Relationships
        //builder.HasOne(i => i.Invoice)
        //    .WithMany()
        //    .HasForeignKey(i => i.InvoiceId)
        //    .OnDelete(DeleteBehavior.Cascade);

        //builder.HasOne(i => i.ClassificationCode)
        //    .WithMany()
        //    .HasForeignKey(i => i.ClassificationCodeId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.CurrencyCode)
        //    .WithMany()
        //    .HasForeignKey(i => i.CurrencyCodeId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.TaxType)
        //    .WithMany()
        //    .HasForeignKey(i => i.TaxTypeId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.UnitMeasurement)
        //    .WithMany()
        //    .HasForeignKey(i => i.UnitMeasurementId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.Country)
        //    .WithMany()
        //    .HasForeignKey(i => i.CountryId)
        //    .OnDelete(DeleteBehavior.Restrict);
    }
}