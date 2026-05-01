using Domain.DTO.EmailDto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.EmailTemplate
{
    public static class AddPdfData
    {
        public static async Task<EmailPdfDto> AddData(Domain.Entities.Invoice invoice, InvoiceLineItem invoiceLineItem,DocumentSubmission documentSubmission)
        {
            var pdf = new EmailPdfDto
            {
                // Invoice basic info
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.IssueDate,
                DocNo = invoice.BillReferenceNumber,
                DocDate = documentSubmission != null ? documentSubmission.SubmissionDate : invoice.CreatedAt,
                EINoiceType = invoice.EInvoiceType?.Description,
                UUID = invoice.Uuid,
                BRN = invoice.Supplier !=null ? invoice.Supplier.SupplierRegistrationNumber : "",
                SubmissionId = invoice.DocumentSubmissions.FirstOrDefault()?.Id.ToString(), // Assuming SubmissionId is a property
                fileName = $"{invoice.InvoiceNumber}_Invoice.pdf", // Just an example
                DocUUID = documentSubmission != null ? documentSubmission.SubmissionUID : "",
                // Totals
                TotalExcludingTax = invoice.TotalExcludingTax.ToString("F2"),
                InvoiceRef = invoice.BillReferenceNumber,
                Tax = invoice.TotalTaxAmount.ToString("F2"),
                Total = invoice.TotalIncludingTax.ToString("F2"),
                netAmount = invoice.TotalExcludingTax.ToString(),
                // Buyer Info
               
                BuyerName = invoice.Buyer.Name,
                BuyerTIN = invoice.Buyer.TIN,
                BuyerEmail = invoice.Buyer.Email,
                BuyerBRN = invoice.Buyer.IdentificationNumber,
                BuyerConatact = invoice.Buyer.ContactNumber,
                SSTId = invoice.Buyer.SSTRegistrationNumber,

                // Shipping Info
                TIN = invoice.ShippingRecipientTIN
            };
            if(invoice.TaxDetails != null)
            {
                pdf.TaxRate = invoice.TaxDetails.Rate.ToString();
                
            }
            // Optional: Build Buyer Address string
            if (invoice.Buyer.Address != null)
            {
                pdf.BuyerAddress = $"{invoice.Buyer.Address.Address1} , {invoice.Buyer.Address.Address2} , {invoice.Buyer.Address.Address3}";
                pdf.postalzone = invoice.Buyer.Address.PostalZone;
                pdf.cityName = invoice.Buyer.Address.CityName;
                if (invoice.Buyer.Address.Country != null)
                {
                    pdf.CountryName = invoice.Buyer.Address.Country.Name;
                }
            }
            if (invoice.Supplier.SupplierAddress != null)
            {
                pdf.SupplierAddress = $"{invoice.Supplier.SupplierAddress.Address1} , {invoice.Supplier.SupplierAddress.Address2} , {invoice.Supplier.SupplierAddress.Address3}";
                pdf.supplierpostalzone = invoice.Supplier.SupplierAddress.PostalZone;
                pdf.supplierCity = invoice.Supplier.SupplierAddress.CityName;
                pdf.SupplierName = invoice.Supplier.SupplierName;
           
                if (invoice.Supplier.SupplierAddress.Country != null)
                {
                    pdf.SupplierCountry = invoice.Supplier.SupplierAddress.Country.Name;
                }
                if(invoice.Supplier.MSICCode != null)
                {
                    pdf.MISCNO = invoice.Supplier.MSICCode.Code;
                }

            }

            // Optional: Add one line item data (assuming only one for simplicity)

            if (invoiceLineItem != null)
            {
                if (invoiceLineItem.ClassificationCode != null)
                {
                    pdf.Classification = invoiceLineItem.ClassificationCode?.Code;
                }
                pdf.Description = invoiceLineItem.Description;
                pdf.Quantity = invoiceLineItem.Quantity.ToString();
                pdf.Price = invoiceLineItem.UnitPrice.ToString("F2");
                pdf.UoM = invoiceLineItem.UnitMeasurement?.ToString(); // Assuming this exists in your model
            }
            

            return pdf;
        }
    }
}
