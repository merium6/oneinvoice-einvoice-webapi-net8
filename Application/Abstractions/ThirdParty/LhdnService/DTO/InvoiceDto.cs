using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService.DTO;
public class InvoiceDto
{
    public SupplierDto Supplier { get; set; }
    public BuyerDto Buyer { get; set; }
    public string EInvoiceVersion { get; set; }
    public string EInvoiceTypeCode { get; set; }
    public string EInvoiceNumber { get; set; }
    public string EInvoiceDate { get; set; }
    public string EInvoiceTime { get; set; }
    public object IssuerDigitalSignature { get; set; }
    public string InvoiceCurrencyCode { get; set; }
    public double CurrencyExchangeRate { get; set; }
    public string FrequencyOfBilling { get; set; }
    public string BillingPeriodStartDate { get; set; }
    public string BillingPeriodEndDate { get; set; }
    public List<InvoiceLineItemDto> InvoiceLineItems { get; set; }
    public string PaymentMode { get; set; }
    public string SupplierBankAccountNumber { get; set; }
    public string PaymentTerms { get; set; }
    public PrePaymentDto PrePayment { get; set; }
    public string BillReferenceNumber { get; set; }
    public TotalsDto Totals { get; set; }
}

public class SupplierDto
{
    public string Name { get; set; }
    public string Tin { get; set; }
    public string RegistrationNumber { get; set; }
    public string SstRegistrationNumber { get; set; }
    public string TourismTaxRegistrationNumber { get; set; }
    public string Email { get; set; }
    public string MsicCode { get; set; }
    public string BusinessActivityDescription { get; set; }
    public string ContactNumber { get; set; }
    public AddressDto Address { get; set; }
}

public class BuyerDto
{
    public string Name { get; set; }
    public string Tin { get; set; }
    public string RegistrationNumber { get; set; }
    public string SstRegistrationNumber { get; set; }
    public string Email { get; set; }
    public string ContactNumber { get; set; }
    public AddressDto Address { get; set; }
}

public class AddressDto
{
    public string AddressLine0 { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string PostalZone { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
}

public class InvoiceLineItemDto
{
    public string Classification { get; set; }
    public string Description { get; set; }
    public UnitPriceDto UnitPrice { get; set; }
    public string TaxType { get; set; }
    public double TaxRate { get; set; }
    public TaxAmountDto TaxAmount { get; set; }
    public string TaxExemptionDetails { get; set; }
    public AmountDto AmountExemptedFromTax { get; set; }
    public SubtotalDto Subtotal { get; set; }
    public TotalExcludingTaxDto TotalExcludingTax { get; set; }
    public double Quantity { get; set; }
    public string Measurement { get; set; }
    public DiscountDto Discount { get; set; }
    public FeeChargeDto FeeCharge { get; set; }
    public string ProductTariffCode { get; set; }
    public string CountryOfOrigin { get; set; }
}

public class UnitPriceDto
{
    public double Amount { get; set; }
    public string CurrencyId { get; set; }
}

public class TaxAmountDto
{
    public double Amount { get; set; }
    public string CurrencyId { get; set; }
}

public class AmountDto
{
    public double Amount { get; set; }
    public string CurrencyId { get; set; }
}

public class SubtotalDto
{
    public double Amount { get; set; }
    public string CurrencyId { get; set; }
}

public class TotalExcludingTaxDto
{
    public double Amount { get; set; }
    public string CurrencyId { get; set; }
}

public class DiscountDto
{
    public double Rate { get; set; }
    public AmountDto Amount { get; set; }
    public string Reason { get; set; }
}

public class FeeChargeDto
{
    public double Rate { get; set; }
    public AmountDto Amount { get; set; }
    public string Reason { get; set; }
}

public class PrePaymentDto
{
    public double Amount { get; set; }
    public string Date { get; set; }
    public string Time { get; set; }
    public string ReferenceNumber { get; set; }
}

public class TotalsDto
{
    public double ExcludingTax { get; set; }
    public double IncludingTax { get; set; }
    public double PayableAmount { get; set; }
    public double NetAmount { get; set; }
    public double DiscountValue { get; set; }
    public double FeeChargeAmount { get; set; }
    public double TaxAmount { get; set; }
    public double RoundingAmount { get; set; }
    public TaxDetailsDto TaxDetails { get; set; }
}

public class TaxDetailsDto
{
    public double TaxableAmountPerType { get; set; }
    public double TaxAmountPerType { get; set; }
    public string TaxExemptionReason { get; set; }
    public double AmountExemptedFromTax { get; set; }
}
