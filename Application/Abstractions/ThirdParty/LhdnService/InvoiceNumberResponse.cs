using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService
{
    public class InvoiceNumberResponse
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string CompanyName { get; set; }
        //public List<InvoiceDetailResponse> InvoiceDetails { get; set; }
    }

    public class InvoiceDetailResponse
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string CompanyName { get; set; }
        //public int ClassificationCodeId { get; set; }
        //public string Description { get; set; } = string.Empty; 
        //public decimal UnitPrice { get; set; }
        //public int TaxTypeId { get; set; }
        //public decimal? TaxRate { get; set; }
        //public decimal TaxAmount { get; set; } 
        //public string? TaxExemptionDetails { get; set; } 
        //public decimal? AmountExemptedFromTax { get; set; } 
        //public decimal Subtotal { get; set; }
        //public decimal TotalExcludingTax { get; set; }
        //public decimal Quantity { get; set; } 
        //public int? UnitMeasurementId { get; set; }
        //public decimal? DiscountRate { get; set; }
        //public decimal? DiscountAmount { get; set; }
        //public decimal? FeeChargeRate { get; set; } 
        //public decimal? FeeChargeAmount { get; set; }
        //public string? ProductTariffCode { get; set; }
        //public int? CountryId { get; set; } 

        //public int DocumentId { get; set; }
        //public string DocumentName { get; set; }
        //public string DocumentStatus { get; set; }
        public List<InvoiceLineItemResponse> InvoiceLineItems { get; set; }
        public List<DocumentInvoiceDetail> DocumentSubmissions { get; set; }
    }
    public class InvoiceLineItemResponse
    {
        public int ClassificationCodeId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int TaxTypeId { get; set; }
        public decimal? TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public string? TaxExemptionDetails { get; set; }
        public decimal? AmountExemptedFromTax { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalExcludingTax { get; set; }
        public decimal Quantity { get; set; }
        public int? UnitMeasurementId { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? FeeChargeRate { get; set; }
        public decimal? FeeChargeAmount { get; set; }
        public string? ProductTariffCode { get; set; }
        public int? CountryId { get; set; }

        public int DocumentId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentStatus { get; set; }
    }
    public class DocumentInvoiceDetail
    {
        public string SubmissionUID { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Status { get; set; } 
        public int DocumentCount { get; set; }
        public DateTime? DateTimeReceived { get; set; }
        public DateTime? DateTimeValidated { get; set; }
        public string? CreatedByUserId { get; set; }
        public string? ErrorMessage { get; set; }
    }

}
