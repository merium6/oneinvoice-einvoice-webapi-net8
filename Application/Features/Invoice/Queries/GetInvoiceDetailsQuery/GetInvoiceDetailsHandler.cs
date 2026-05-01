using Application.Abstractions.Messaging;
using Application.Common.Interfaces;
using Application.Features.Invoice.Queries.GetInvoiceDetailsQuery.Dtos;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceDetailsQuery;
internal sealed class GetInvoiceDetailsHandler : IQueryHandler<GetInvoiceDetailsQuery, GenerateQrCodeInvoiceDto>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IQrCodeService _qrCodeService;
    private readonly IDocumentDetailRepository _documentDetailRepository;
    private readonly IConfiguration _configuration;

    public GetInvoiceDetailsHandler(IInvoiceRepository invoiceRepository, IQrCodeService qrCodeService, IDocumentDetailRepository documentDetailRepository
        , IConfiguration configuration)
    {
        _invoiceRepository = invoiceRepository;
        _qrCodeService = qrCodeService;
        _documentDetailRepository = documentDetailRepository;
        _configuration = configuration;
    }

    public async Task<Result<GenerateQrCodeInvoiceDto>> Handle(GetInvoiceDetailsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.InvoiceId == null && string.IsNullOrWhiteSpace(request.InvoiceNumber) && string.IsNullOrWhiteSpace(request.Uuid))
            {
                return Result.Failure<GenerateQrCodeInvoiceDto>(new Error("Invoice.InvalidQuery", "At least one parameter (InvoiceId, InvoiceNumber, or Uuid) is required."));
            }

            var invoice = await _invoiceRepository.GetByAnyAsync(request.InvoiceId, request.InvoiceNumber, request.Uuid);

            if (invoice is null)
            {
                return Result.Failure<GenerateQrCodeInvoiceDto>(new Error("Invoice.NotFound", "Invoice not found."));
            }
            if (string.IsNullOrWhiteSpace(invoice.Uuid))
            {
                return Result.Failure<GenerateQrCodeInvoiceDto>(new Error("Invoice.NotFound", "Uuid not found"));
            }

            //Fetch document details
            var documentDetail = await _documentDetailRepository.GetByUuIdAsync(invoice.Uuid);
            //if (documentDetail is null)
            //{
            //    return Result.Failure<GenerateQrCodeInvoiceDto>(new Error("DocumentDetail.NotFound", "Document detail not found for this Uuid"));
            //}
            if (string.IsNullOrWhiteSpace(documentDetail?.LongId) || documentDetail == null)
            {
                var documentDetailPartialDto = new GenerateQrCodeInvoiceDto
                {
                    //Uuid = documentDetail.Uuid,
                    InvoiceNumber = invoice.InvoiceNumber,
                    //TotalAmount = documentDetail.TotalNetAmount,
                    //IssueDate = documentDetail.DateTimeIssued.Value,
                    FreeTradeAgreementInfo = invoice.FreeTradeAgreementInfo,
                    ShippingRecipientIDType = invoice.ShippingRecipientIDType,
                    ShippingRecipientName = invoice.ShippingRecipientName,
                    ShippingRecipientRegistrationNumber = invoice.ShippingRecipientRegistrationNumber,
                    ShippingRecipientTIN = invoice.ShippingRecipientTIN,
                    SupplierBankAccount = invoice.SupplierBankAccount,
                    SupplierId = invoice.SupplierId,
                    BillingPeriodStart = invoice.BillingPeriodStart,
                    DigitalSignature = invoice.DigitalSignature,
                    DocumentSubmissions = invoice.DocumentSubmissions,
                    HasAdditionalCharges = invoice.HasAdditionalCharges,
                    AdditionalChargesAmount = invoice.AdditionalChargesAmount,
                    AdditionalChargesReason = invoice.AdditionalChargesReason,
                    AmountExemptedFromTax = invoice.AmountExemptedFromTax,
                    CertifiedExporterAuthorizationNumber = invoice.CertifiedExporterAuthorizationNumber,
                    InvoiceAdditionalDiscountAmount = invoice.InvoiceAdditionalDiscountAmount,
                    InvoiceAdditionalFeeAmount = invoice.InvoiceAdditionalFeeAmount,
                    BillingFrequency = invoice.BillingFrequency,
                    BillingPeriodEnd = invoice.BillingPeriodEnd,
                    BillReferenceNumber = invoice.BillReferenceNumber,
                    Supplier = invoice.Supplier,
                    Buyer = invoice.Buyer,
                    PrePaymentAmount = invoice.PrePaymentAmount,
                    RoundingAmount = invoice.RoundingAmount,
                    BuyerId = invoice.BuyerId,
                    TotalAmount = invoice.TotalAmount,
                    TotalFeeChargeAmount = invoice.TotalFeeChargeAmount,
                    TotalNetAmount = invoice.TotalNetAmount,
                    TotalPayableAmount = invoice.TotalPayableAmount,
                    TotalTaxableAmount = invoice.TotalTaxableAmount,
                    TotalTaxAmount = invoice.TotalTaxAmount,
                    TaxDetails = invoice.TaxDetails,
                    TaxExemptionDetails = invoice.TaxExemptionDetails,
                    TaxTypeId = invoice.TaxTypeId,
                    TotalDiscountValue = invoice.TotalDiscountValue,
                    CurrencyExchangeRate = invoice.CurrencyExchangeRate,
                    Currency = invoice.Currency,
                    IssueDate = invoice.IssueDate,
                    TotalTaxAmountPerTaxType = invoice.TotalTaxAmountPerTaxType,
                    EInvoiceType = invoice.EInvoiceType,
                    EInvoiceTypeId = invoice.EInvoiceTypeId,
                    TotalExcludingTax = invoice.TotalExcludingTax,
                    TotalIncludingTax = invoice.TotalIncludingTax,
                    IssueTime = invoice.IssueTime,
                    CurrencyCodeId = invoice.CurrencyCodeId,
                    CustomsFormReferenceNumber = invoice.CustomsFormReferenceNumber,
                    CustomsFormReferenceNumberK2 = invoice.CustomsFormReferenceNumberK2,
                    Incoterms = invoice.Incoterms,
                    InvoiceLineItems = invoice.InvoiceLineItems,
                    InvoiceVersion = invoice.InvoiceVersion,
                    OtherChargesDetails = invoice.OtherChargesDetails,
                    PaymentModeDetails = invoice.PaymentModeDetails,
                    PaymentModeId = invoice.PaymentModeId,
                    PaymentTerms = invoice.PaymentTerms,
                    PrePaymentDate = invoice.PrePaymentDate,
                    PrePaymentReference = invoice.PrePaymentReference,
                    PrePaymentTime = invoice.PrePaymentTime,
                    Uuid = invoice.Uuid,
                    InvoiceLhdnStatus = invoice.InvoiceLhdnStatus

                };
                //return Result.Failure<GenerateQrCodeInvoiceDto>(new Error("DocumentDetail.NotFound", "Document detail not found"));
                return Result.Success(documentDetailPartialDto, "Could not get the complete Document detail");
            }

            // Construct QR code string
            string baseUrl = _configuration["QrCodeUrl"] ?? string.Empty;
            string qrCodeString = $"{baseUrl}{invoice.Uuid}/share/{documentDetail.LongId}";
            var qrCode = _qrCodeService.GenerateQrCodeBase64(qrCodeString);

            var invoiceDto = new GenerateQrCodeInvoiceDto
            {
                Base64QrCode = qrCode,
                InvoiceNumber = invoice.InvoiceNumber,
                FreeTradeAgreementInfo = invoice.FreeTradeAgreementInfo,
                ShippingAddressId = invoice.ShippingAddressId,
                ShippingRecipientIDType = invoice.ShippingRecipientIDType,
                ShippingRecipientName = invoice.ShippingRecipientName,
                ShippingRecipientRegistrationNumber = invoice.ShippingRecipientRegistrationNumber,
                ShippingRecipientTIN = invoice.ShippingRecipientTIN,
                SupplierBankAccount = invoice.SupplierBankAccount,
                SupplierId = invoice.SupplierId,
                BillingPeriodStart = invoice.BillingPeriodStart,
                DigitalSignature = invoice.DigitalSignature,
                DocumentSubmissions = invoice.DocumentSubmissions,
                HasAdditionalCharges = invoice.HasAdditionalCharges,
                AdditionalChargesAmount = invoice.AdditionalChargesAmount,
                AdditionalChargesReason = invoice.AdditionalChargesReason,
                AmountExemptedFromTax = invoice.AmountExemptedFromTax,
                CertifiedExporterAuthorizationNumber = invoice.CertifiedExporterAuthorizationNumber,
                InvoiceAdditionalDiscountAmount = invoice.InvoiceAdditionalDiscountAmount,
                InvoiceAdditionalFeeAmount = invoice.InvoiceAdditionalFeeAmount,
                BillingFrequency = invoice.BillingFrequency,
                BillingPeriodEnd = invoice.BillingPeriodEnd,
                BillReferenceNumber = invoice.BillReferenceNumber,
                Supplier = invoice.Supplier,
                Buyer = invoice.Buyer,
                PrePaymentAmount = invoice.PrePaymentAmount,
                RoundingAmount = invoice.RoundingAmount,
                BuyerId = invoice.BuyerId,
                TotalAmount = invoice.TotalAmount,
                TotalFeeChargeAmount = invoice.TotalFeeChargeAmount,
                TotalNetAmount = invoice.TotalNetAmount,
                TotalPayableAmount = invoice.TotalPayableAmount,
                TotalTaxableAmount = invoice.TotalTaxableAmount,
                TotalTaxAmount = invoice.TotalTaxAmount,
                TaxDetails = invoice.TaxDetails,
                TaxExemptionDetails = invoice.TaxExemptionDetails,
                TaxTypeId = invoice.TaxTypeId,
                TotalDiscountValue = invoice.TotalDiscountValue,
                CurrencyExchangeRate = invoice.CurrencyExchangeRate,
                Currency = invoice.Currency,
                IssueDate = invoice.IssueDate,
                TotalTaxAmountPerTaxType = invoice.TotalTaxAmountPerTaxType,
                EInvoiceType = invoice.EInvoiceType,
                EInvoiceTypeId = invoice.EInvoiceTypeId,
                TotalExcludingTax = invoice.TotalExcludingTax,
                TotalIncludingTax = invoice.TotalIncludingTax,
                IssueTime = invoice.IssueTime,
                CurrencyCodeId = invoice.CurrencyCodeId,
                CustomsFormReferenceNumber = invoice.CustomsFormReferenceNumber,
                CustomsFormReferenceNumberK2 = invoice.CustomsFormReferenceNumberK2,
                Incoterms = invoice.Incoterms,
                InvoiceLineItems = invoice.InvoiceLineItems,
                InvoiceVersion = invoice.InvoiceVersion,
                OtherChargesDetails = invoice.OtherChargesDetails,
                PaymentModeDetails = invoice.PaymentModeDetails,
                PaymentModeId = invoice.PaymentModeId,
                PaymentTerms = invoice.PaymentTerms,
                PrePaymentDate = invoice.PrePaymentDate,
                PrePaymentReference = invoice.PrePaymentReference,
                PrePaymentTime = invoice.PrePaymentTime,
                Uuid = invoice.Uuid,
                InvoiceLhdnStatus = invoice.InvoiceLhdnStatus
            };

            return Result.Success(invoiceDto, "Invoice retrieved successfully.");
        }
        catch (Exception ex)
        {
            return Result.Failure<GenerateQrCodeInvoiceDto>(new Error("Server.Error", $"An unexpected error occurred: {ex.Message}"));
            //throw;
        }
        
    }
}