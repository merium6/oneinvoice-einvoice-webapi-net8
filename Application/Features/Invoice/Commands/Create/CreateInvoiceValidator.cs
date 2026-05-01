using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.Create;
public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceValidator()
    {
        
        RuleFor(x => x.InvoiceNumber)
            .NotEmpty().WithMessage("Invoice number is required")
            .MaximumLength(50).WithMessage("Invoice number cannot exceed 50 characters");

        RuleFor(x => x.BuyerId)
            .GreaterThan(0).WithMessage("Buyer ID must be a valid positive number");

        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Supplier ID must be a valid positive number");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("Total amount must be greater than zero");

        RuleFor(x => x.InvoiceVersion)
            .NotEmpty().WithMessage("Invoice version is required");

        RuleFor(x => x.InvoiceTypeCodeId)
            .GreaterThan(0).WithMessage("Invoice type code is required");

        //RuleFor(x => x.IssueDate)
        //    .NotEmpty().WithMessage("Issue date is required");

        //RuleFor(x => x.IssueTime)
        //    .NotEmpty().WithMessage("Issue time is required");

        //RuleFor(x => x)
        //    .Must(x =>
        //    {
        //        var issueDateTime = x.IssueDate.Date.Add(x.IssueTime);
        //        return issueDateTime <= DateTime.UtcNow;
        //    })
        //    .WithMessage("Issue date and time cannot be in the future");

        //RuleFor(x => x).Must(x =>
        //{
        //    var issueDateTime = x.IssueDate.Date.Add(x.IssueTime);
        //    return issueDateTime >= DateTime.UtcNow.AddHours(-72);
        //})
        //    .WithMessage("Issue date and time cannot be earlier than 72 hours ago");

        RuleFor(x => x)
            .Must(x =>
            {
                var LocalIssueDateTime = x.IssueDate.Date.Add(x.IssueTime);
                //var malysiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
                //var malysiaTimeZone = TimeZoneInfo.ConvertTimeToUtc(LocalIssueDateTime, TimeZoneInfo.FindSystemTimeZoneById("Asia/Kuala_Lumpur"));
                //var issueDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(LocalIssueDateTime, malysiaTimeZone);
                return LocalIssueDateTime <= DateTime.UtcNow;
            })
            .WithMessage("Issue date and time cannot be in the future");

        RuleFor(x => x).Must(x =>
        {
            var localIssueDateTime = x.IssueDate.Date.Add(x.IssueTime);
            //var malysiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
            //var issueDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(localIssueDateTime, TimeZoneInfo.FindSystemTimeZoneById("Asia/Kuala_Lumpur"));
            //var issueDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(localIssueDateTime, malysiaTimeZone);
            return localIssueDateTime >= DateTime.UtcNow.AddHours(-72);
        })
            .WithMessage("Issue date and time cannot be earlier than 72 hours ago");

        //RuleFor(x => x.DigitalSignature)
        //    .NotEmpty().WithMessage("Digital signature is required");

        RuleFor(x => x.CurrencyCodeId)
            .GreaterThan(0).WithMessage("Currency code is required");

        RuleFor(x => x.TotalExcludingTax)
            .GreaterThanOrEqualTo(0).WithMessage("Total excluding tax must be 0 or more");

        RuleFor(x => x.TotalIncludingTax)
            .GreaterThanOrEqualTo(0).WithMessage("Total including tax must be 0 or more");

        RuleFor(x => x.TotalPayableAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Total payable amount must be 0 or more");

        RuleFor(x => x.TotalTaxAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Total tax amount must be 0 or more");

        RuleFor(x => x.CertifiedExporterAuthorizationNumber)
            .MaximumLength(50).WithMessage("Certified Exporter Authorization Number cannot exceed 50 characters");

        RuleFor(x => x.CustomsFormReferenceNumberK2)
           .MaximumLength(50).WithMessage("Custom Form Refernce Number K2 cannot exceed 50 characters");

        RuleFor(x => x.FreeTradeAgreementInfo)
           .MaximumLength(50).WithMessage("Free Trade Agreement info cannot exceed 50 characters");

        RuleFor(x => x.Incoterms)
           .MaximumLength(50).WithMessage("Incoterms cannot exceed 50 characters");

        RuleFor(x => x.CustomsFormReferenceNumber)
           .MaximumLength(50).WithMessage("Custom from refernce Number cannot exceed 50 characters");

        RuleFor(x => x.ShippingRecipientRegistrationNumber)
           .MaximumLength(50).WithMessage("Shipping Recepient registration Number cannot exceed 50 characters");

        RuleFor(x => x.ShippingRecipientIDType)
            .MaximumLength(50).WithMessage("Shipping recipient ID type can not exceed 50 characters");

        RuleFor(x => x.ShippingRecipientName)
            .MaximumLength(100).WithMessage("Shipping recipient name can not exceed 100 characters");

        RuleFor(x => x.TaxExemptionDetails)
            .MaximumLength(500).WithMessage("Tax exemption details can not exceed 500 characters");

        RuleFor(x => x.BillReferenceNumber)
            .MaximumLength(100).WithMessage("Bill refence number can not exceed 100 characters");

        RuleFor(x => x.PrePaymentReference)
            .MaximumLength(100).WithMessage("PrePayment refernce can not exceed 100 characters");

        RuleFor(x => x.PaymentTerms)
            .MaximumLength(50).WithMessage("Payment terms can not exceed 50 characters");

        RuleFor(x => x.SupplierBankAccount)
            .MaximumLength(50).WithMessage("Supplier bank account can not exceed 50 characters");

        RuleFor(x => x.BillingFrequency)
            .MaximumLength(50).WithMessage("Billing frequency can not exceed 50 characters");

        RuleFor(x => x.AdditionalChargesReason)
            .MaximumLength(500).WithMessage("Additional charges reason can not exceed 500 characters");

        RuleFor(x => x.OtherChargesDetails)
            .MaximumLength(500).WithMessage("Other charges detail can not exceed 500 characters");

        //RuleFor(x => x.ShippingRecipientPostalZone) 
        //    .NotEmpty().WithMessage("Shipping recipient postal zone is required");

        //RuleFor(x => x.ShippingRecipientCityName)
        //    .NotEmpty().WithMessage("Shipping recipient city name is required");

        //RuleFor(x => x.ShippingRecipientStateId)
        //    .GreaterThan(0).WithMessage("Shipping recipient state ID must be a valid positive number");

        //RuleFor(x => x.ShippingRecipientCountryId)
        //    .GreaterThan(0).WithMessage("Shipping recipient country ID must be a valid positive number");

        // Optional Fields Validation
        When(x => x.CurrencyExchangeRate.HasValue, () =>
        {
            RuleFor(x => x.CurrencyExchangeRate)
                .GreaterThanOrEqualTo(0).WithMessage("Currency exchange rate must be greater than zero");
                //.When(x => x.CurrencyExchangeRate != 0);
        });

        When(x => x.PrePaymentAmount.HasValue, () =>
        {
            RuleFor(x => x.PrePaymentAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Pre-payment amount must be 0 or more");
        });

        When(x => x.PrePaymentDate.HasValue, () =>
        {
            RuleFor(x => x.PrePaymentDate)
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Pre-payment date cannot be in the future");
        });

        When(x => x.BillingPeriodStart.HasValue && x.BillingPeriodEnd.HasValue, () =>
        {
            RuleFor(x => x.BillingPeriodEnd)
                .GreaterThanOrEqualTo(x => x.BillingPeriodStart.Value)
                .WithMessage("Billing period end date must be after start date");
        });
        //When(x => x.BillingPeriodStart.HasValue && x.BillingPeriodEnd.HasValue &&
        //  x.BillingPeriodStart.Value != default && x.BillingPeriodEnd.Value != default, () =>
        //  {
        //      RuleFor(x => x.BillingPeriodEnd)
        //          .GreaterThanOrEqualTo(x => x.BillingPeriodStart.Value)
        //          .WithMessage("Billing period end date must be after start date");
        //  });

        When(x => x.AdditionalChargesAmount.HasValue, () =>
        {
            RuleFor(x => x.AdditionalChargesAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Additional charges must be 0 or more");
        });
    }
}

public class CreateInvoiceLineItemValidator : AbstractValidator<CreateInvoiceLineItemCommand>
{
    public CreateInvoiceLineItemValidator()
    {
        RuleFor(x => x.ClassificationCodeId)
            .GreaterThan(0).WithMessage("Classification Code ID is required");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Unit price must be greater than zero");

        RuleFor(x => x.TaxAmount)
            .GreaterThan(0).WithMessage("Tax amount must be greater than zero");

        RuleFor(x => x.Subtotal)
            .GreaterThan(0).WithMessage("Sub total must be greater than zero");

        RuleFor(x => x.TotalExcludingTax)
            .GreaterThan(0).WithMessage("Total excluding tax must be greater than zero");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero");
    }
}

public class CreateBuyerValidator : AbstractValidator<CreateBuyerCommand>
{
    public CreateBuyerValidator()
    {
        RuleFor(x => x.BuyerName)
            .NotEmpty().WithMessage("Buyer name is required");

        RuleFor(x => x.BuyerTIN)
            .NotEmpty().WithMessage("Buyer TIN is required");

        RuleFor(x => x.BuyerIDType)
            .NotEmpty().WithMessage("Buyer ID Type is required");

        RuleFor(x => x.BuyerIdentificationNumber)
            .NotEmpty().WithMessage("Buyer Identification Number is required");

        RuleFor(x => x.BuyerSSTRegistrationNumber)
            .NotEmpty().WithMessage("Buyer SST Registration Number is required");

        RuleFor(x => x.BuyerAddress1)
            .NotEmpty().WithMessage("Buyer address is required");

        RuleFor(x => x.BuyerContactNumber)
            .NotEmpty().WithMessage("Buyer Contact Number is required");

        //RuleFor(x => x.BuyerPostalZone)
        //    .NotEmpty().WithMessage("Buyer Postal Zone is required");

        //RuleFor(x => x.BuyerCityName)
        //    .NotEmpty().WithMessage("Buyer City Name is required");

        //RuleFor(x => x.BuyerStateId)
        //.GreaterThan(0).WithMessage("Buyer State Id is required");

        //RuleFor(x => x.BuyerCountryId)
        //.GreaterThan(0).WithMessage("Buyer Country Id is required");
    }
}