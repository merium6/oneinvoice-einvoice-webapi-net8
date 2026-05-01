using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class InvoiceLineItem : BaseEntity<int>
{
    public int ClassificationCodeId { get; private set; } // Foreign key reference to ClassificationCode
    public string Description { get; private set; } = string.Empty; // Product/Service Description
    public decimal UnitPrice { get; private set; } // Price per unit
    public int TaxTypeId { get; private set; } // Foreign key reference to TaxType
    public decimal? TaxRate { get; private set; } // Tax Rate (Optional)
    public decimal TaxAmount { get; private set; } // Tax Amount
    public string? TaxExemptionDetails { get; private set; } // Tax Exemption Reason (Optional)
    public decimal? AmountExemptedFromTax { get; private set; } // Amount exempted from tax (Optional)
    public decimal Subtotal { get; private set; } // Subtotal per line item
    public decimal TotalExcludingTax { get; private set; } // Total Amount before tax
    public decimal Quantity { get; private set; } // Quantity of product/service
    public int? UnitMeasurementId { get; private set; } // Foreign key reference to UnitMeasurement (Optional)
    public decimal? DiscountRate { get; private set; } // Discount rate (Optional)
    public decimal? DiscountAmount { get; private set; } // Discount amount (Optional)
    public decimal? FeeChargeRate { get; private set; } // Fee/Charge Rate (Optional)
    public decimal? FeeChargeAmount { get; private set; } // Fee/Charge Amount (Optional)
    public string? ProductTariffCode { get; private set; } // Harmonized System Code (Optional)
    public int? CountryId { get; private set; } // Foreign key reference to Country (Optional)

    // Foreign Key
    public int InvoiceId { get; private set; } // Foreign key reference to Invoice

    // Navigation Properties
    public Invoice Invoice { get; set; } // Navigation to Invoice
    public ClassificationCode ClassificationCode { get; set; } // Navigation to ClassificationCode
    //public CurrencyCode CurrencyCode { get; set; } // Navigation to CurrencyCode
    public TaxType TaxType { get; set; } // Navigation to TaxType
    public UnitMeasurement? UnitMeasurement { get; set; } // Navigation to UnitMeasurement (Optional)
    public Country? Country { get; set; } // Navigation to Country (Optional)

    // ✅ Private parameterless constructor for EF Core
    private InvoiceLineItem() { }

    // ✅ Constructor for Creating Invoice Line Item
    public InvoiceLineItem(
        int invoiceId,
        int classificationCodeId,
        string description,
        decimal unitPrice,
        int taxTypeId,
        decimal? taxRate,
        decimal taxAmount,
        string? taxExemptionDetails,
        decimal? amountExemptedFromTax,
        decimal subtotal,
        decimal totalExcludingTax,
        decimal quantity,
        int? unitMeasurementId,
        decimal? discountRate,
        decimal? discountAmount,
        decimal? feeChargeRate,
        decimal? feeChargeAmount,
        string? productTariffCode,
        int? countryId)
    {
        InvoiceId = invoiceId;
        ClassificationCodeId = classificationCodeId;
        Description = description ?? throw new ArgumentNullException(nameof(description));
        UnitPrice = unitPrice;
        TaxTypeId = taxTypeId;
        TaxRate = taxRate;
        TaxAmount = taxAmount;
        TaxExemptionDetails = taxExemptionDetails;
        AmountExemptedFromTax = amountExemptedFromTax;
        Subtotal = subtotal;
        TotalExcludingTax = totalExcludingTax;
        Quantity = quantity;
        UnitMeasurementId = unitMeasurementId;
        DiscountRate = discountRate;
        DiscountAmount = discountAmount;
        FeeChargeRate = feeChargeRate;
        FeeChargeAmount = feeChargeAmount;
        ProductTariffCode = productTariffCode;
        CountryId = countryId;
    }
}