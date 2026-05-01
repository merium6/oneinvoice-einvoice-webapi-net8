using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Domain.DTO.EmailDto
{
    public class EmailPdfDto
    {
        public string? InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string? BuyerName { get; set; }
        public string? BuyerAddress { get; set; }
        public string? Subtotal { get; set; }
        public string? Tax { get; set; }
        public string? Total { get; set; }
        public string? BuyerEmail { get; set; }
        public string? BuyerTIN { get; set; }
        public string? BuyerBRN { get; set; }
        public string? BuyerConatact { get; set; }
        public string? TIN { get; set; }
        public string? BRN { get; set; }
        public string? UUID { get; set; }
        public string? SubmissionId { get; set; }
        public string? SSTId { get; set; }
        public string? fileName { get; set; }
        public string? MISCNO { get; set; }
        public string? DocNo { get; set; } 
        public DateTime? DocDate { get; set; }
        public string? EINoiceType { get; set; }
         public string? Price { get;set; }
        public string? UoM { get;set; }
        public string? Quantity { get;set; }
        public string? Classification { get;set; }
        public string? Description { get; set; }
       
       public string? CountryName { get; set; }
        public string? TaxRate { get; set; }
        public string? cityName { get; set; }

        public string? postalzone { get; set; }

        public string? SupplierAddress { get; set; }
        public string? supplierCity { get; set; }

        public string? supplierpostalzone { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierCountry { get; set; }
        public string? netAmount { get; set; }
        public string? TotalExcludingTax { get; set; }
        public string? DocUUID { get; set; }
        public string? InvoiceRef { get; set; }

    }
}
