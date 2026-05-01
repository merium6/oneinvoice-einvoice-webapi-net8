using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Invoice : BaseEntity<int>
{
    public string InvoiceNumber { get; private set; } = string.Empty;
    public int BuyerId { get; private set; } // Buyer ID (FK)
    public int SupplierId { get; private set; } // Supplier ID (FK)
    public decimal TotalAmount { get; private set; } // Total Invoice Amount
    public string InvoiceVersion { get; private set; } = "1.0"; // e-Invoice Version
    public int EInvoiceTypeId { get; private set; } // Change from string to int
    public DateTime IssueDate { get; private set; } // Invoice Date
    public TimeSpan IssueTime { get; private set; } // Invoice Time
    public string DigitalSignature { get; private set; } = string.Empty; // Issuer’s Digital Signature
    public int CurrencyCodeId { get; private set; } // Foreign key reference to CurrencyCode
    public decimal? CurrencyExchangeRate { get; private set; } // Currency Exchange Rate (Optional)
    public string? BillingFrequency { get; private set; } // Frequency of Billing (Optional)
    public DateTime? BillingPeriodStart { get; private set; } // Billing Period Start Date
    public DateTime? BillingPeriodEnd { get; private set; } // Billing Period End Date
    public int? PaymentModeId { get; private set; } // Payment Mode (FK to PaymentMode)
    public string? SupplierBankAccount { get; private set; } // Supplier’s Bank Account (Optional)
    public string? PaymentTerms { get; private set; } // Payment Terms (Optional)
    public decimal? PrePaymentAmount { get; private set; } // PrePayment Amount (Optional)
    public DateTime? PrePaymentDate { get; private set; } // PrePayment Date (Optional)
    public TimeSpan? PrePaymentTime { get; private set; } // PrePayment Time (Optional)
    public string? PrePaymentReference { get; private set; } // PrePayment Reference Number (Optional)
    public string? BillReferenceNumber { get; private set; } // Bill Reference Number (Optional)

    // Tax-related Fields
    public decimal TotalExcludingTax { get; private set; } // Total Excluding Tax
    public decimal TotalIncludingTax { get; private set; } // Total Including Tax
    public decimal TotalPayableAmount { get; private set; } // Total Payable Amount
    public decimal? TotalNetAmount { get; private set; } // Total Net Amount (Optional)
    public decimal? TotalDiscountValue { get; private set; } // Total Discount Value (Optional)
    public decimal? TotalFeeChargeAmount { get; private set; } // Total Fee / Charge Amount (Optional)
    public decimal TotalTaxAmount { get; private set; } // Total Tax Amount
    public decimal? RoundingAmount { get; private set; } // Rounding Amount (Optional)
    public decimal? TotalTaxableAmount { get; private set; } // Total Taxable Amount Per Tax Type (Optional)
    public decimal? TotalTaxAmountPerTaxType { get; private set; } // Total Tax Amount Per Tax Type (Optional)
    public string? TaxExemptionDetails { get; private set; } // Details of Tax Exemption (Optional)
    public decimal? AmountExemptedFromTax { get; private set; } // Amount Exempted from Tax (Optional)
    public int? TaxTypeId { get; private set; } // Tax Type (FK to TaxType)
    public decimal? InvoiceAdditionalDiscountAmount { get; private set; } // Invoice Additional Discount Amount (Optional)
    public decimal? InvoiceAdditionalFeeAmount { get; private set; } // Invoice Additional Fee Amount (Optional)


    // Optional Fields
    public string? ShippingRecipientName { get; private set; }
    public int? ShippingAddressId { get; private set; }  // Nullable to keep relation optional
    public string? ShippingRecipientTIN { get; private set; }
    public string? ShippingRecipientIDType { get; private set; } // ID Type (e.g., Registration, Identification, Passport Number)
    public string? ShippingRecipientRegistrationNumber { get; private set; }
    public string? CustomsFormReferenceNumber { get; private set; }
    public string? Incoterms { get; private set; }
    public string? FreeTradeAgreementInfo { get; private set; }
    public string? CertifiedExporterAuthorizationNumber { get; private set; }
    public string? CustomsFormReferenceNumberK2 { get; private set; }
    public string? OtherChargesDetails { get; private set; }
    public bool? HasAdditionalCharges { get; private set; }
    public decimal? AdditionalChargesAmount { get; private set; }
    public string? AdditionalChargesReason { get; private set; }
    public string? Uuid { get; private set; } // Optional UUID
    public string? InvoiceLhdnStatus { get; private set; }



    // Navigation Property (Optional Relation)
    public Address? ShippingAddress { get; private set; }
    // Navigation Properties (Foreign Keys)
    public Buyer Buyer { get; set; } // Buyer Reference
    public Company Supplier { get; set; } // Supplier Reference (Supplier is Company)
    public List<InvoiceLineItem> InvoiceLineItems { get; set; } = new(); // Invoice Line Items

    public List<DocumentSubmission> DocumentSubmissions { get; set; } = new();

    // Relationships
    public EInvoiceType EInvoiceType { get; set; } // Foreign Key to EInvoiceType
    public CurrencyCode Currency { get; set; } // Foreign Key to CurrencyCode
    public PaymentMode PaymentModeDetails { get; set; } // Foreign Key to PaymentMode
    public TaxType TaxDetails { get; set; } // Foreign Key to TaxType

    private Invoice() { }

    public Invoice(
    string invoiceNumber, int buyerId, int supplierId, decimal totalAmount,
    string invoiceVersion, int invoiceTypeCodeId, DateTime issueDate, TimeSpan issueTime,
    string digitalSignature, int currencyCodeId, decimal? currencyExchangeRate,
    string? billingFrequency, DateTime? billingPeriodStart, DateTime? billingPeriodEnd,
    int? paymentModeId, string? supplierBankAccount, string? paymentTerms,
    decimal? prePaymentAmount, DateTime? prePaymentDate, TimeSpan? prePaymentTime,
    string? prePaymentReference, string? billReferenceNumber, decimal totalExcludingTax,
    decimal totalIncludingTax, decimal totalPayableAmount, decimal? totalNetAmount,
    decimal? totalDiscountValue, decimal? totalFeeChargeAmount, decimal totalTaxAmount,
    decimal? roundingAmount, decimal? totalTaxableAmount, decimal? totalTaxAmountPerTaxType,
    string? taxExemptionDetails, decimal? amountExemptedFromTax, int? taxTypeId,
    decimal? invoiceAdditionalDiscountAmount, decimal? invoiceAdditionalFeeAmount,
    string? shippingRecipientName, int? shippingRecipientAddressId, string? shippingRecipientTIN,
    string? shippingRecipientRegistrationNumber, string? customsFormReferenceNumber,
    string? incoterms, string? freeTradeAgreementInfo, string? certifiedExporterAuthorizationNumber,
    string? customsFormReferenceNumberK2, string? otherChargesDetails, bool? hasAdditionalCharges,
    decimal? additionalChargesAmount, string? additionalChargesReason)
    {
        InvoiceNumber = invoiceNumber ?? throw new ArgumentNullException(nameof(invoiceNumber));
        BuyerId = buyerId;
        SupplierId = supplierId;
        TotalAmount = totalAmount;
        InvoiceVersion = invoiceVersion;
        EInvoiceTypeId = invoiceTypeCodeId;
        IssueDate = issueDate;
        IssueTime = issueTime;
        DigitalSignature = digitalSignature;
        CurrencyCodeId = currencyCodeId;
        CurrencyExchangeRate = currencyExchangeRate;
        BillingFrequency = billingFrequency;
        BillingPeriodStart = billingPeriodStart;
        BillingPeriodEnd = billingPeriodEnd;
        PaymentModeId = paymentModeId;
        SupplierBankAccount = supplierBankAccount;
        PaymentTerms = paymentTerms;
        PrePaymentAmount = prePaymentAmount;
        PrePaymentDate = prePaymentDate;
        PrePaymentTime = prePaymentTime;
        PrePaymentReference = prePaymentReference;
        BillReferenceNumber = billReferenceNumber;
        TotalExcludingTax = totalExcludingTax;
        TotalIncludingTax = totalIncludingTax;
        TotalPayableAmount = totalPayableAmount;
        TotalNetAmount = totalNetAmount;
        TotalDiscountValue = totalDiscountValue;
        TotalFeeChargeAmount = totalFeeChargeAmount;
        TotalTaxAmount = totalTaxAmount;
        RoundingAmount = roundingAmount;
        TotalTaxableAmount = totalTaxableAmount;
        TotalTaxAmountPerTaxType = totalTaxAmountPerTaxType;
        TaxExemptionDetails = taxExemptionDetails;
        AmountExemptedFromTax = amountExemptedFromTax;
        TaxTypeId = taxTypeId;
        InvoiceAdditionalDiscountAmount = invoiceAdditionalDiscountAmount;
        InvoiceAdditionalFeeAmount = invoiceAdditionalFeeAmount;
        ShippingRecipientName = shippingRecipientName;
        ShippingAddressId = shippingRecipientAddressId;
        ShippingRecipientTIN = shippingRecipientTIN;
        ShippingRecipientRegistrationNumber = shippingRecipientRegistrationNumber;
        CustomsFormReferenceNumber = customsFormReferenceNumber;
        Incoterms = incoterms;
        FreeTradeAgreementInfo = freeTradeAgreementInfo;
        CertifiedExporterAuthorizationNumber = certifiedExporterAuthorizationNumber;
        CustomsFormReferenceNumberK2 = customsFormReferenceNumberK2;
        OtherChargesDetails = otherChargesDetails;
        HasAdditionalCharges = hasAdditionalCharges;
        AdditionalChargesAmount = additionalChargesAmount;
        AdditionalChargesReason = additionalChargesReason;
    }

    public Invoice(
        int id,
    string invoiceNumber, int buyerId, int supplierId, decimal totalAmount,
    string invoiceVersion, int invoiceTypeCodeId, DateTime issueDate, TimeSpan issueTime,
    string digitalSignature, int currencyCodeId, decimal? currencyExchangeRate,
    string? billingFrequency, DateTime? billingPeriodStart, DateTime? billingPeriodEnd,
    int? paymentModeId, string? supplierBankAccount, string? paymentTerms,
    decimal? prePaymentAmount, DateTime? prePaymentDate, TimeSpan? prePaymentTime,
    string? prePaymentReference, string? billReferenceNumber, decimal totalExcludingTax,
    decimal totalIncludingTax, decimal totalPayableAmount, decimal? totalNetAmount,
    decimal? totalDiscountValue, decimal? totalFeeChargeAmount, decimal totalTaxAmount,
    decimal? roundingAmount, decimal? totalTaxableAmount, decimal? totalTaxAmountPerTaxType,
    string? taxExemptionDetails, decimal? amountExemptedFromTax, int? taxTypeId,
    decimal? invoiceAdditionalDiscountAmount, decimal? invoiceAdditionalFeeAmount,
    string? shippingRecipientName, int? shippingRecipientAddressId, string? shippingRecipientTIN,
    string? shippingRecipientRegistrationNumber, string? customsFormReferenceNumber,
    string? incoterms, string? freeTradeAgreementInfo, string? certifiedExporterAuthorizationNumber,
    string? customsFormReferenceNumberK2, string? otherChargesDetails, bool? hasAdditionalCharges,
    decimal? additionalChargesAmount, string? additionalChargesReason)
    {
        Id = id;
        InvoiceNumber = invoiceNumber ?? throw new ArgumentNullException(nameof(invoiceNumber));
        BuyerId = buyerId;
        SupplierId = supplierId;
        TotalAmount = totalAmount;
        InvoiceVersion = invoiceVersion;
        EInvoiceTypeId = invoiceTypeCodeId;
        IssueDate = issueDate;
        IssueTime = issueTime;
        DigitalSignature = digitalSignature;
        CurrencyCodeId = currencyCodeId;
        CurrencyExchangeRate = currencyExchangeRate;
        BillingFrequency = billingFrequency;
        BillingPeriodStart = billingPeriodStart;
        BillingPeriodEnd = billingPeriodEnd;
        PaymentModeId = paymentModeId;
        SupplierBankAccount = supplierBankAccount;
        PaymentTerms = paymentTerms;
        PrePaymentAmount = prePaymentAmount;
        PrePaymentDate = prePaymentDate;
        PrePaymentTime = prePaymentTime;
        PrePaymentReference = prePaymentReference;
        BillReferenceNumber = billReferenceNumber;
        TotalExcludingTax = totalExcludingTax;
        TotalIncludingTax = totalIncludingTax;
        TotalPayableAmount = totalPayableAmount;
        TotalNetAmount = totalNetAmount;
        TotalDiscountValue = totalDiscountValue;
        TotalFeeChargeAmount = totalFeeChargeAmount;
        TotalTaxAmount = totalTaxAmount;
        RoundingAmount = roundingAmount;
        TotalTaxableAmount = totalTaxableAmount;
        TotalTaxAmountPerTaxType = totalTaxAmountPerTaxType;
        TaxExemptionDetails = taxExemptionDetails;
        AmountExemptedFromTax = amountExemptedFromTax;
        TaxTypeId = taxTypeId;
        InvoiceAdditionalDiscountAmount = invoiceAdditionalDiscountAmount;
        InvoiceAdditionalFeeAmount = invoiceAdditionalFeeAmount;
        ShippingRecipientName = shippingRecipientName;
        ShippingAddressId = shippingRecipientAddressId;
        ShippingRecipientTIN = shippingRecipientTIN;
        ShippingRecipientRegistrationNumber = shippingRecipientRegistrationNumber;
        CustomsFormReferenceNumber = customsFormReferenceNumber;
        Incoterms = incoterms;
        FreeTradeAgreementInfo = freeTradeAgreementInfo;
        CertifiedExporterAuthorizationNumber = certifiedExporterAuthorizationNumber;
        CustomsFormReferenceNumberK2 = customsFormReferenceNumberK2;
        OtherChargesDetails = otherChargesDetails;
        HasAdditionalCharges = hasAdditionalCharges;
        AdditionalChargesAmount = additionalChargesAmount;
        AdditionalChargesReason = additionalChargesReason;
    }

    public void SetUuid(string? uuid)
    {
        Uuid = uuid;
    }
   
    public void SetInvoiceLhdnStatus(string? status)
    {
        InvoiceLhdnStatus = status;
    }
}