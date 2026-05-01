using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceDetailsQuery.Dtos
{
    public class GenerateQrCodeInvoiceDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public int BuyerId { get; set; } // Buyer ID (FK)
        public int SupplierId { get; set; } // Supplier ID (FK)
        public decimal TotalAmount { get; set; } // Total Invoice Amount
        public string InvoiceVersion { get; set; } = "1.0"; // e-Invoice Version
        public int EInvoiceTypeId { get; set; } // Change from string to int
        public DateTime IssueDate { get; set; } // Invoice Date
        public TimeSpan IssueTime { get; set; } // Invoice Time
        public string DigitalSignature { get; set; } = string.Empty; // Issuer’s Digital Signature
        public int CurrencyCodeId { get; set; } // Foreign key reference to CurrencyCode
        public decimal? CurrencyExchangeRate { get; set; } // Currency Exchange Rate (Optional)
        public string? BillingFrequency { get; set; } // Frequency of Billing (Optional)
        public DateTime? BillingPeriodStart { get; set; } // Billing Period Start Date
        public DateTime? BillingPeriodEnd { get; set; } // Billing Period End Date
        public int? PaymentModeId { get; set; } // Payment Mode (FK to PaymentMode)
        public string? SupplierBankAccount { get; set; } // Supplier’s Bank Account (Optional)
        public string? PaymentTerms { get; set; } // Payment Terms (Optional)
        public decimal? PrePaymentAmount { get; set; } // PrePayment Amount (Optional)
        public DateTime? PrePaymentDate { get; set; } // PrePayment Date (Optional)
        public TimeSpan? PrePaymentTime { get; set; } // PrePayment Time (Optional)
        public string? PrePaymentReference { get; set; } // PrePayment Reference Number (Optional)
        public string? BillReferenceNumber { get; set; } // Bill Reference Number (Optional)

        // Tax-related Fields
        public decimal TotalExcludingTax { get; set; } // Total Excluding Tax
        public decimal TotalIncludingTax { get; set; } // Total Including Tax
        public decimal TotalPayableAmount { get; set; } // Total Payable Amount
        public decimal? TotalNetAmount { get; set; } // Total Net Amount (Optional)
        public decimal? TotalDiscountValue { get; set; } // Total Discount Value (Optional)
        public decimal? TotalFeeChargeAmount { get; set; } // Total Fee / Charge Amount (Optional)
        public decimal TotalTaxAmount { get; set; } // Total Tax Amount
        public decimal? RoundingAmount { get; set; } // Rounding Amount (Optional)
        public decimal? TotalTaxableAmount { get; set; } // Total Taxable Amount Per Tax Type (Optional)
        public decimal? TotalTaxAmountPerTaxType { get; set; } // Total Tax Amount Per Tax Type (Optional)
        public string? TaxExemptionDetails { get; set; } // Details of Tax Exemption (Optional)
        public decimal? AmountExemptedFromTax { get; set; } // Amount Exempted from Tax (Optional)
        public int? TaxTypeId { get; set; } // Tax Type (FK to TaxType)
        public decimal? InvoiceAdditionalDiscountAmount { get; set; } // Invoice Additional Discount Amount (Optional)
        public decimal? InvoiceAdditionalFeeAmount { get; set; } // Invoice Additional Fee Amount (Optional)


        // Optional Fields
        public string? ShippingRecipientName { get; set; }
        public int? ShippingAddressId { get; set; }  // Nullable to keep relation optional
        public string? ShippingRecipientTIN { get; set; }
        public string? ShippingRecipientIDType { get; set; } // ID Type (e.g., Registration, Identification, Passport Number)
        public string? ShippingRecipientRegistrationNumber { get; set; }
        public string? CustomsFormReferenceNumber { get; set; }
        public string? Incoterms { get; set; }
        public string? FreeTradeAgreementInfo { get; set; }
        public string? CertifiedExporterAuthorizationNumber { get; set; }
        public string? CustomsFormReferenceNumberK2 { get; set; }
        public string? OtherChargesDetails { get; set; }
        public bool? HasAdditionalCharges { get; set; }
        public decimal? AdditionalChargesAmount { get; set; }
        public string? AdditionalChargesReason { get; set; }
        public string? Uuid { get; set; } // Optional UUID
        public string? Base64QrCode { get; set; }
        public string? InvoiceLhdnStatus { get; set; }



        // Navigation Property (Optional Relation)
        public Domain.Entities.Address? ShippingAddress { get; private set; }
        // Navigation Properties (Foreign Keys)
        public Buyer Buyer { get; set; } // Buyer Reference
        public Domain.Entities.Company Supplier { get; set; } // Supplier Reference (Supplier is Company)
        public List<InvoiceLineItem> InvoiceLineItems { get; set; } = new(); // Invoice Line Items

        public List<DocumentSubmission> DocumentSubmissions { get; set; } = new();

        // Relationships
        public Domain.Entities.EInvoiceType EInvoiceType { get; set; } // Foreign Key to EInvoiceType
        public CurrencyCode Currency { get; set; } // Foreign Key to CurrencyCode
        public Domain.Entities.PaymentMode PaymentModeDetails { get; set; } // Foreign Key to PaymentMode
        public Domain.Entities.TaxType TaxDetails { get; set; } // Foreign Key to TaxType
    }
}
