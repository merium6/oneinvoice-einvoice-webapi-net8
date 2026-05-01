
using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Domain;
using Domain.Entities;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;

using System.Text;
using System.Threading.Tasks;

namespace Application.Common.EmailTemplate
{
    public static class PdfTemplate
    {
        public static async Task<EmailTemplateDTO> GeneratePdfTemplate(EmailPdfDto emailPdfDto)
        {
            try {
                // HTML content
                string htmlFileName = "invoice.html";
                string htmlFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmailTemplate", htmlFileName);
                string htmlContent = System.IO.File.ReadAllText(htmlFilePath);
                var placeholderValues = new Dictionary<string, string>
                                            {
                                                        { "TIN" , emailPdfDto.TIN ?? emailPdfDto.TIN ?? ""   },
                                                        { "Total" , emailPdfDto.Total ?? emailPdfDto.Total ?? ""  },
                                                        { "BuyerTIN", emailPdfDto.BuyerTIN ?? emailPdfDto.BuyerTIN ?? "" },
                                                        { "BuyerEmail", emailPdfDto.BuyerEmail ?? emailPdfDto.BuyerEmail ?? "" },
                                                        { "BRN", emailPdfDto.BRN ?? emailPdfDto.BRN  ?? "" },
                                                        { "BuyerAddress", emailPdfDto.BuyerAddress ?? emailPdfDto.BuyerAddress?? "" },
                                                        { "BuyerBRN", emailPdfDto.BuyerBRN ?? emailPdfDto.BuyerBRN ?? "" },
                                                        { "BuyerConatact", emailPdfDto.BuyerConatact ?? emailPdfDto.BuyerConatact ?? "" },
                                                        { "BuyerName",  emailPdfDto.BuyerName ?? emailPdfDto.BuyerName ?? ""},
                                                        { "InvoiceDate", emailPdfDto.InvoiceDate.ToString() },
                                                        { "SSTId", emailPdfDto.SSTId ??  emailPdfDto.SSTId ?? "" },
                                                        { "UUID" , emailPdfDto.UUID ?? emailPdfDto.UUID ?? "" },
                                                        { "SubmissionId" , emailPdfDto.SubmissionId ?? emailPdfDto.SubmissionId ?? "" },
                                                        { "Subtotal" , emailPdfDto.Subtotal ?? emailPdfDto.Subtotal ?? "" },
                                                        { "BuyerAddress" , emailPdfDto.Tax ?? emailPdfDto.Tax ?? "" },
                                                        { "MISCNO" , emailPdfDto.MISCNO ?? emailPdfDto.MISCNO ?? "" },
                                                        { "EINoiceType" , emailPdfDto.EINoiceType ?? emailPdfDto.EINoiceType ?? "" },
                                                        { "DocDate" , emailPdfDto.DocDate.ToString()  },
                                                        { "DocNo" , emailPdfDto.DocNo ?? emailPdfDto.DocNo ?? "" },
                                                         { "UoM" , emailPdfDto.UoM ?? emailPdfDto.UoM ?? "" },
                                                          { "Classification" , emailPdfDto.Classification ?? emailPdfDto.Classification ?? "" },
                                                           { "Price" , emailPdfDto.Price ?? emailPdfDto.Price ?? "" },
                                                            { "Description" , emailPdfDto.Description ?? emailPdfDto.Description ?? "" },
                                                              { "Quantity" , emailPdfDto.Quantity ?? emailPdfDto.Quantity ?? "" },


                                                    };

                byte[] pdfBytes = PdfService.GeneratePdf2(htmlContent, placeholderValues);
                return new EmailTemplateDTO
                {
                    PdfBytes = pdfBytes,
                    EmailSubject = "Invoice",
                    FileName = emailPdfDto.fileName
                };
            }catch(Exception ex)
            {
                throw;
            }
}

    }
}
