using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Application.Common.EmailTemplate;
using Application.Common.Interfaces;
using Domain.DTO.EmailDto;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class PdfTemplate : IPdfTemplate
    {
        private readonly string _logoPath;
        private readonly string _wkhtmltoxPath;
        public PdfTemplate(IConfiguration configuration)
        {
            _logoPath = configuration["Invoice:InvoiceTemplate"] ?? "Assets/invoice.html";
            _wkhtmltoxPath = configuration["Invoice:WKhtmltoxexe"] ?? "Assets/EmailTemplate/bin/wkhtmltopdf.exe";
        }
        
        public byte[] GeneratePdf2(string htmlContent, Dictionary<string, string> placeholderValues)
        {
            try
            {
                // Replace placeholders in HTML content
                foreach (var keyValue in placeholderValues)
                {
                    htmlContent = htmlContent.Replace($"{{{{{keyValue.Key}}}}}", keyValue.Value);
                }

                // Get wkhtmltopdf executable path
                string wkhtmltopdfPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebApi", _wkhtmltoxPath));

                // Generate temporary HTML and PDF paths
                string tempHtmlFileName = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".html");
                string outputPdfFileName = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".pdf");

                // Write HTML to temp file
                File.WriteAllText(tempHtmlFileName, htmlContent);

                // Set up wkhtmltopdf process
                var psi = new ProcessStartInfo
                {
                    FileName = wkhtmltopdfPath,
                    Arguments = $"\"{tempHtmlFileName}\" \"{outputPdfFileName}\"",
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        throw new Exception($"wkhtmltopdf failed with exit code {process.ExitCode}. Error: {error}");
                    }
                }

                // Read the generated PDF file
                byte[] pdfBytes = File.ReadAllBytes(outputPdfFileName);

                // Cleanup
                File.Delete(tempHtmlFileName);
                File.Delete(outputPdfFileName);

                return pdfBytes;
            }
            catch (Exception ex)
            {
                // Optionally log ex.Message
                throw new Exception("PDF generation failed: " + ex.Message, ex);
            }
        }


        public async Task<EmailTemplateDTO> GeneratePdfTemplate(EmailPdfDto emailPdfDto, string QrCode)
        {
            try
            {
                // HTML content

                string htmlFilePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebApi", _logoPath));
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
                                                        { "MISCNO" , emailPdfDto.MISCNO ?? emailPdfDto.MISCNO ?? "" },
                                                        { "EINoiceType" , emailPdfDto.EINoiceType ?? emailPdfDto.EINoiceType ?? "" },
                                                        { "DocDate" , emailPdfDto.DocDate.ToString()  },
                                                        { "DocNo" , emailPdfDto.DocNo ?? emailPdfDto.DocNo ?? "" },
                                                        { "UoM" , emailPdfDto.UoM ?? emailPdfDto.UoM ?? "" },
                                                        { "Classification" , emailPdfDto.Classification ?? emailPdfDto.Classification ?? "" },
                                                        { "Price" , emailPdfDto.Price ?? emailPdfDto.Price ?? "" },
                                                        { "CountryName" , emailPdfDto.CountryName ?? emailPdfDto.CountryName ?? "" },
                                                        { "TaxRate" , emailPdfDto.TaxRate ?? emailPdfDto.TaxRate ?? "" },
                                                        { "cityName" , emailPdfDto.cityName ?? emailPdfDto.cityName ?? "" },
                                                        { "postalzone" , emailPdfDto.postalzone ?? emailPdfDto.postalzone ?? "" },
                                                        { "SupplierAddress" , emailPdfDto.SupplierAddress ?? emailPdfDto.SupplierAddress ?? "" },
                                                        { "supplierCity" , emailPdfDto.supplierCity ?? emailPdfDto.supplierCity ?? "" },
                                                        { "supplierpostalzone" , emailPdfDto.supplierpostalzone ?? emailPdfDto.supplierpostalzone ?? "" },
                                                        { "SupplierName" , emailPdfDto.SupplierName ?? emailPdfDto.SupplierName ?? "" },
                                                        { "SupplierCountry" , emailPdfDto.SupplierCountry ?? emailPdfDto.SupplierCountry ?? "" },
                                                        { "TotalExcludingTax" , emailPdfDto.TotalExcludingTax ?? emailPdfDto.TotalExcludingTax ?? "" },
                                                        { "netAmount" , emailPdfDto.netAmount ?? emailPdfDto.netAmount ?? "" },
                                                        { "Tax" , emailPdfDto.Tax ?? emailPdfDto.Tax ?? "" },
                                                        { "Quantity" , emailPdfDto.Quantity ?? emailPdfDto.Quantity ?? "" },
                                                        { "Description" , emailPdfDto.Description ?? emailPdfDto.Description ?? "" },
                                                         { "QrCode" , QrCode ?? QrCode ?? "" },
                                                         { "InvoiceRef" , emailPdfDto.InvoiceRef ?? emailPdfDto.InvoiceRef ?? "" },
                                                         { "DocUUID" , emailPdfDto.DocUUID ?? emailPdfDto.DocUUID ?? "" },


                                                    };

                byte[] pdfBytes = GeneratePdf2(htmlContent, placeholderValues);
                return new EmailTemplateDTO
                {
                    PdfBytes = pdfBytes,
                    EmailSubject = "Invoice",
                    FileName = emailPdfDto.fileName
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
