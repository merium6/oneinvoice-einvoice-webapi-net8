using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.Create;
public sealed record CreateInvoiceCommand(
    string InvoiceNumber,
    CreateBuyerCommand Buyer, //add supplier + buyer sst registration number // also add supplierTourismTax
    int? BuyerId,
    int SupplierId,
    decimal TotalAmount,
    string InvoiceVersion,
    int InvoiceTypeCodeId,
    DateTime IssueDate,
    TimeSpan IssueTime,
    string DigitalSignature,
    decimal? CurrencyExchangeRate,
    string? BillingFrequency, //add
    DateTime? BillingPeriodStart,
    DateTime? BillingPeriodEnd,
    string? SupplierBankAccount,
    string? PaymentTerms,
    decimal? PrePaymentAmount,
    DateTime? PrePaymentDate,
    TimeSpan? PrePaymentTime,
    string? PrePaymentReference,
    string? BillReferenceNumber,
    decimal TotalExcludingTax,
    decimal TotalIncludingTax,
    decimal TotalPayableAmount,
    decimal? TotalNetAmount,
    decimal? TotalDiscountValue,
    decimal? TotalFeeChargeAmount,
    decimal TotalTaxAmount,
    decimal? RoundingAmount,
    decimal? TotalTaxableAmount,
    decimal? TotalTaxAmountPerTaxType,
    string? TaxExemptionDetails,
    decimal? AmountExemptedFromTax,
    int? TaxTypeId,
    decimal? InvoiceAdditionalDiscountAmount,
    decimal? InvoiceAdditionalFeeAmount,
    string? ShippingRecipientName,
    string? ShippingRecipientTIN, //add
    string? ShippingRecipientIDType, //add
    string? ShippingRecipientRegistrationNumber,
    string? ShippingRecipientAddress1,
    string? ShippingRecipientAddress2,
    string? ShippingRecipientAddress3,
    string? ShippingRecipientPostalZone,
    string? ShippingRecipientCityName,
    int? ShippingRecipientStateId,
    int? ShippingRecipientCountryId,
    string? CustomsFormReferenceNumber,
    string? Incoterms,
    string? FreeTradeAgreementInfo,
    string? CertifiedExporterAuthorizationNumber,
    string? CustomsFormReferenceNumberK2,
    string? OtherChargesDetails,
    bool? HasAdditionalCharges,
    decimal? AdditionalChargesAmount,
    string? AdditionalChargesReason,
    List<CreateInvoiceLineItemCommand> InvoiceLineItems,
    int CurrencyCodeId,
     int? PaymentModeId
) : ICommand;

public sealed record CreateInvoiceLineItemCommand(
       int ClassificationCodeId, // Foreign key reference to ClassificationCode
       string Description, // Product/Service Description
       decimal UnitPrice, // Price per unit
       int TaxTypeId, // Foreign key reference to TaxType
       decimal? TaxRate, // Tax Rate (Optional)
       decimal TaxAmount, // Tax Amount
       string? TaxExemptionDetails, // Tax Exemption Reason (Optional)
       decimal? AmountExemptedFromTax, // Amount exempted from tax (Optional)
       decimal Subtotal, // Subtotal per line item
       decimal TotalExcludingTax, // Total Amount before tax
       decimal Quantity, // Quantity of product/service
       int? UnitMeasurementId, // Foreign key reference to UnitMeasurement (Optional)
       decimal? DiscountRate, // Discount rate (Optional)
       decimal? DiscountAmount, // Discount amount (Optional)
       decimal? FeeChargeRate, // Fee/Charge Rate (Optional)
       decimal? FeeChargeAmount, // Fee/Charge Amount (Optional)
       string? ProductTariffCode, // Harmonized System Code (Optional)
       int? CountryId // Foreign key reference to Country (Optional)
   );
public sealed record CreateBuyerCommand(
       string BuyerName, // Buyer's Name
       string BuyerTIN, // Buyer's TIN
       string BuyerIDType, // Buyer's ID Type
       string BuyerIdentificationNumber, // Buyer's Registration/ID/Passport Number
       string BuyerSSTRegistrationNumber, // Buyer's SST Registration Number
       string? BuyerEmail, // Buyer's Email (Optional)
       string BuyerContactNumber, // Buyer's Contact Number

        // Address Fields
        string BuyerAddress1, // Address Line 1
        string? BuyerAddress2, // Address Line 2 (Optional)
        string? BuyerAddress3, // Address Line 3 (Optional)
        string BuyerPostalZone, // Postal Code
        string BuyerCityName, // City Name
        int BuyerStateId, // Foreign Key to State
        int BuyerCountryId // Foreign Key to Country
   );