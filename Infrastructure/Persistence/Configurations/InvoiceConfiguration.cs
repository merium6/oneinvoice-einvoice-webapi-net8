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
public class InvoiceConfiguration : BaseEntityConfiguration<Invoice>
{
    public override void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices", "Invoice");  // "invoice" is the schema

        builder.HasKey(i => i.Id);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.TotalAmount)
              .HasColumnType("decimal(18, 2)")
              .IsRequired();

        builder.Property(i => i.InvoiceVersion)
           .IsRequired()
           .HasMaxLength(10);

        builder.Property(i => i.EInvoiceTypeId)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(i => i.IssueDate)
            .IsRequired();

        builder.Property(i => i.IssueTime)
            .IsRequired();

        builder.Property(i => i.DigitalSignature)
            .IsRequired()
            .HasMaxLength(500);

        //builder.Property(i => i.CurrencyCodeId)
        //    .IsRequired()
        //    .HasMaxLength(3);

        builder.Property(i => i.CurrencyExchangeRate)
            .HasPrecision(18, 4);

        builder.Property(i => i.BillingFrequency)
            .HasMaxLength(50);

        builder.Property(i => i.BillingPeriodStart);

        builder.Property(i => i.BillingPeriodEnd);

        builder.Property(i => i.PaymentModeId)
            .HasMaxLength(50);

        builder.Property(i => i.SupplierBankAccount)
            .HasMaxLength(50);

        builder.Property(i => i.PaymentTerms)
            .HasMaxLength(50);

        builder.Property(i => i.PrePaymentAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.PrePaymentDate);

        builder.Property(i => i.PrePaymentTime);

        builder.Property(i => i.PrePaymentReference)
            .HasMaxLength(100);

        builder.Property(i => i.BillReferenceNumber)
            .HasMaxLength(100);

        builder.Property(i => i.TotalExcludingTax)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.TotalIncludingTax)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.TotalPayableAmount)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.TotalNetAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TotalDiscountValue)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TotalFeeChargeAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TotalTaxAmount)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(i => i.RoundingAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TotalTaxableAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TotalTaxAmountPerTaxType)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TaxExemptionDetails)
            .HasMaxLength(500);

        builder.Property(i => i.AmountExemptedFromTax)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.TaxTypeId)
            .HasMaxLength(50);

        builder.Property(i => i.InvoiceAdditionalDiscountAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.InvoiceAdditionalFeeAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.ShippingRecipientName)
            .HasMaxLength(100);

        builder.Property(i => i.ShippingRecipientTIN)
            .HasMaxLength(50);

        builder.Property(i => i.ShippingRecipientIDType) 
           .HasMaxLength(50);


        builder.Property(i => i.ShippingRecipientRegistrationNumber)
            .HasMaxLength(50);

        builder.Property(i => i.CustomsFormReferenceNumber)
            .HasMaxLength(50);

        builder.Property(i => i.Incoterms)
            .HasMaxLength(50);

        builder.Property(i => i.FreeTradeAgreementInfo)
            .HasMaxLength(50);

        builder.Property(i => i.CertifiedExporterAuthorizationNumber)
            .HasMaxLength(50);

        builder.Property(i => i.CustomsFormReferenceNumberK2)
            .HasMaxLength(50);

        builder.Property(i => i.OtherChargesDetails)
            .HasMaxLength(500);

        builder.Property(i => i.AdditionalChargesAmount)
            .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.AdditionalChargesReason)
            .HasMaxLength(500);

        builder.Property(i => i.HasAdditionalCharges)
            .IsRequired();

        builder.Property(i => i.Uuid)
          .HasMaxLength(100);

        builder.Property(i => i.InvoiceLhdnStatus)
            .HasMaxLength(50);
        // Foreign Key Relationships
        //builder.HasOne(i => i.Buyer)
        //    .WithMany()
        //    .HasForeignKey(i => i.BuyerId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.Supplier)
        //    .WithMany()
        //    .HasForeignKey(i => i.SupplierId)
        //    .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.EInvoiceType)
            .WithMany()
            .HasForeignKey(i => i.EInvoiceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.Currency)
        //    .WithMany()
        //    .HasForeignKey(i => i.CurrencyCodeId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.PaymentModeDetails)
        //    .WithMany()
        //    .HasForeignKey(i => i.PaymentModeId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.TaxDetails)
        //    .WithMany()
        //    .HasForeignKey(i => i.TaxTypeId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(i => i.ShippingAddress)
        //    .WithMany()
        //    .HasForeignKey(i => i.ShippingAddressId)
        //    .OnDelete(DeleteBehavior.SetNull);

        //builder.HasMany(i => i.InvoiceLineItems)
        //    .WithOne()
        //    .HasForeignKey(i => i.InvoiceId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}