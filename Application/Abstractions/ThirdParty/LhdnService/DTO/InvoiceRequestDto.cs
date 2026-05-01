using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService.DTO;
public class InvoiceRequestDto
{
    // Invoice Header
    public string InvoiceNumber { get; set; }
    public DateTime IssueDate { get; set; }
    public TimeSpan IssueTime { get; set; }
    public string InvoiceTypeCodeListVersionId { get; set; }
    public string InvoiceTypeCodeValue { get; set; }
    public string CurrencyCode { get; set; }
    public DateTime BillingPeriodStart { get; set; }
    public DateTime BillingPeriodEnd { get; set; }
    public string BillReferenceNumber { get; set; }
    public string BillingFrequency { get; set; }

    // Supplier (Seller) Details
    public string SupplierTIN { get; set; }
    public string SupplierIdentificationNumber { get; set; }
    public string SupplierCityName { get; set; }
    public string SupplierPostalZone { get; set; }
    public string SupplierStateId { get; set; }
    public string SupplierAddress { get; set; }
    public string SupplierCountryId { get; set; }
    public string SupplierName { get; set; }
    public string SupplierContactNumber { get; set; }
    public string SupplierEmail { get; set; }
    public string SupplierMiscName { get; set; }
    public string SupplierMISCCode { get; set; }
    public string SupplierRegistrationNumber { get; set; }
    public string SupplierTourismTaxNumber { get; set; }

    // Buyer (Customer) Details
    public string BuyerIdentificationNumber { get; set; }
    public string BuyerTin { get; set; }
    public string IDType { get; set; }
    public string BuyerCityName { get; set; }
    public string BuyerPostalZone { get; set; }
    public string BuyerStateId { get; set; }
    public string BuyerAddress1 { get; set; }
    public string BuyerCountryId { get; set; }
    public string BuyerName { get; set; }
    public string BuyerContactNumber { get; set; }
    public string BuyerEmail { get; set; }
    public string BuyerSSTRegistrationNumber { get; set; }

    // Shipping Recipient Details (optional)
    public string ShippingRecipientTIN { get; set; }
    public string ShippingRecipientCityName { get; set; }
    public string ShippingRecipientPostalZone { get; set; }
    public string? ShippingRecipientStateId { get; set; }
    public string ShippingRecipientAddress1 { get; set; }
    public string? ShippingRecipientCountryId { get; set; }
    public string ShippingRecipientName { get; set; }
    public string ShippingRecipientIDType { get; set; }

    // Payment & Prepayment Details
    public string PaymentModeId { get; set; }
    public string SupplierBankAccount { get; set; }
    public string PaymentTerms { get; set; }
    public string PrePaymentReference { get; set; }
    public double PrePaymentAmount { get; set; }
    public DateTime PrePaymentDate { get; set; }
    public TimeSpan PrePaymentTime { get; set; }

    // Tax and Monetary Totals
    public double TotalTaxAmount { get; set; }
    public double TotalTaxableAmount { get; set; }
    public string TaxTypeId { get; set; }
    public double TaxRate { get; set; }
    public string TaxExemptionDetails { get; set; }
    public double TotalExcludingTax { get; set; }
    public double TotalIncludingTax { get; set; }
    public double InvoiceAdditionalDiscountAmount { get; set; }
    public double InvoiceAdditionalFeeAmount { get; set; }
    public double RoundingAmount { get; set; }
    public double TotalPayableAmount { get; set; }
    public double TotalNetAmount { get; set; }
    public double TotalDiscountValue { get; set; }
    public double TotalFeeChargeAmount { get; set; }
    public double TotalTaxAmountPerTaxType { get; set; }
    public double AmountExemptedFromTax { get; set; }
    // Collection of Invoice Line Items
    public List<InvoiceLineItemsDto> InvoiceLineItems { get; set; } = new List<InvoiceLineItemsDto>();

    public string? CustomsFormReferenceNumber { get; set; }
    public string? Incoterms { get; set; }
    public string? FreeTradeAgreementInfo { get; set; }
    public string? CertifiedExporterAuthorizationNumber { get; set; }
    public string? CustomsFormReferenceNumberK2 { get; set; }
    public string? OtherChargesDetails { get; set; }
    public string? AdditionalChargesReason { get; set; }
}

