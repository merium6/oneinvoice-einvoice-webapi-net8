using Application.Features.Invoice.Commands.Create;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.Update;

 public class UpdateInvoiceValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceValidator()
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

        RuleFor(x => x.IssueDate)
            .NotEmpty().WithMessage("Issue date is required");

        RuleFor(x => x.IssueTime)
            .NotEmpty().WithMessage("Issue time is required");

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

        RuleFor(x => x.ShippingRecipientIDType)
            .NotEmpty().WithMessage("Shipping recipient ID type is required");

        RuleFor(x => x.ShippingRecipientName)
            .NotEmpty().WithMessage("Shipping recipient name is required");

        RuleFor(x => x.ShippingRecipientPostalZone)
            .NotEmpty().WithMessage("Shipping recipient postal zone is required");

        RuleFor(x => x.ShippingRecipientCityName)
            .NotEmpty().WithMessage("Shipping recipient city name is required");

        RuleFor(x => x.ShippingRecipientStateId)
            .GreaterThan(0).WithMessage("Shipping recipient state ID must be a valid positive number");

        RuleFor(x => x.ShippingRecipientCountryId)
            .GreaterThan(0).WithMessage("Shipping recipient country ID must be a valid positive number");

        // Optional Fields Validation
        When(x => x.CurrencyExchangeRate.HasValue, () =>
        {
            RuleFor(x => x.CurrencyExchangeRate)
                .GreaterThan(0).WithMessage("Currency exchange rate must be greater than zero");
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

        When(x => x.AdditionalChargesAmount.HasValue, () =>
        {
            RuleFor(x => x.AdditionalChargesAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Additional charges must be 0 or more");
        });
    }
    public class UpdateInvoiceLineItemValidator : AbstractValidator<UpdateInvoiceLineItemCommand>
    {
        public UpdateInvoiceLineItemValidator()
        {
            RuleFor(x => x.ClassificationCodeId)
                .GreaterThan(0).WithMessage("Classification Code ID is required");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Unit price must be greater than zero");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero");
        }
    }
    public class UpdateBuyerValidator : AbstractValidator<UpdateBuyerCommand>
    {
        public UpdateBuyerValidator()
        {
            RuleFor(x => x.BuyerName)
                .NotEmpty().WithMessage("Buyer name is required");

            RuleFor(x => x.BuyerTIN)
                .NotEmpty().WithMessage("Buyer TIN is required");

            RuleFor(x => x.BuyerIDType)
                .NotEmpty().WithMessage("Buyer ID Type is required");

            RuleFor(x => x.BuyerIdentificationNumber)
                .NotEmpty().WithMessage("Buyer Identification Number is required");

            RuleFor(x => x.BuyerContactNumber)
                .NotEmpty().WithMessage("Buyer Contact Number is required");

            RuleFor(x => x.BuyerPostalZone)
                .NotEmpty().WithMessage("Buyer Postal Zone is required");

            RuleFor(x => x.BuyerCityName)
                .NotEmpty().WithMessage("Buyer City Name is required");

            RuleFor(x => x.BuyerStateId)
            .GreaterThan(0).WithMessage("Buyer State Id is required");

            RuleFor(x => x.BuyerCountryId)
            .GreaterThan(0).WithMessage("Buyer Country Id is required");
        }
    }
}
