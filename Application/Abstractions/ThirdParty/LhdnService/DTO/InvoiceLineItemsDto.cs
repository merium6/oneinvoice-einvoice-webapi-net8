using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService.DTO
{
    public class InvoiceLineItemsDto
    {
        public int LineNumber { get; set; }
        public string UnitMeasurement { get; set; }
        public int Quantity { get; set; }
        public string CurrencyCode { get; set; }
        public double Subtotal { get; set; }
        public double DiscountAmount { get; set; }
        public double DiscountRate { get; set; }
        public double TaxAmount { get; set; }
        public double TotalExcludingTax { get; set; }
        public string TaxTypeId { get; set; }
        public double TaxRate { get; set; }
        public string TaxExemptionDetails { get; set; }
        public string Description { get; set; }
        public string CountryId { get; set; }
        public string ClassificationCodeId { get; set; }
        public double UnitPrice { get; set; }
    }
}
