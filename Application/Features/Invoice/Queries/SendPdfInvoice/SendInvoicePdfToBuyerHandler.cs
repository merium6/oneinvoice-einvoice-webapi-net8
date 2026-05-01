using Application.Abstractions.Messaging;
using Application.Common.EmailTemplate;
using Application.Common.Interfaces;
using Application.Features.Invoice.Queries.SenPdfInvoice;
using Domain.DTO.EmailDto;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.SendPdfInvoice
{
    public class SendInvoicePdfToBuyerHandler : IQueryHandler<SendInvoicePdfToBuyerQuery, List<EmailStatusDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISendEmail _emailSender;
        private readonly IPdfTemplate _template;
        private readonly IConfiguration _configuration;
        private readonly IQrCodeService _qrCodeService;
        public SendInvoicePdfToBuyerHandler(IUnitOfWork unitOfWork, ISendEmail emailSender, IPdfTemplate template, IConfiguration configuration, IQrCodeService qrCodeService)
        {
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
            _template = template;
            _configuration = configuration;
            _qrCodeService = qrCodeService;
        }

        public async Task<Result<List<EmailStatusDto>>> Handle(SendInvoicePdfToBuyerQuery request, CancellationToken cancellationToken)
        {

            var EmailStatus = new List<EmailStatusDto>();   
            try
            {
                //Fetch Invoice List  to Generate Pdf
                var InvoiceList = await _unitOfWork.Invoices.GetInvoiceByInvoiceNumAsync(request.SendEmailDto);
                if(InvoiceList.Count == 0 && InvoiceList == null)
                {

                    return Result.Failure<List<EmailStatusDto>>(new Error("Ivoice.NotFound", "Invoice detail not found"));
                }
                foreach (var item in InvoiceList)
                {
                    var InvoiceLineItems = await _unitOfWork.InvoiceLineItems.GetByInvoiceIdAsync(item.Id);
                    var DocSubmissionData = await _unitOfWork.Invoices.GetSubmitedDocByInvoiceIdAsync(item.Id);
                    if (InvoiceLineItems != null && DocSubmissionData != null)
                    {
                        // Generate QrCode For Pdf
                        if (item.Uuid != null)
                        {
                            var qrCode = await QrCodeGenerator(item.Uuid);

                            var PDfData = await AddPdfData.AddData(item, InvoiceLineItems,DocSubmissionData);
                            // Generate Pdf
                            var pdf = await _template.GeneratePdfTemplate(PDfData, qrCode.Value);
                            // Send Email With Pdf
                            await _emailSender.SendEmailWithAttachment(pdf.PdfBytes, pdf.FileName, PDfData.BuyerEmail, pdf.EmailSubject, pdf.EmailBody);
                            var sendEmail = new EmailStatusDto
                                ()
                            {
                                Name = item.Buyer.Name,
                                EmailStatus = "Deliver",
                                Message = "Email Send Successfully"
                            };
                            EmailStatus.Add(sendEmail);
                        }
                        else
                        {
                            var sendEmail = new EmailStatusDto
                                ()
                            {
                                Name = item.Buyer.Name,
                                EmailStatus = "Failed",
                                Message = "Email Sending Failed .Uuid is Require"
                            };
                            EmailStatus.Add(sendEmail);
                        }
                    }
                    else
                    {
                        var sendEmail = new EmailStatusDto
    ()
                        {
                            Name = item.Buyer.Name,
                            EmailStatus = "Failed",
                            Message = "Email Sending Failed ,InvoiceItems not found"
                        };
                        EmailStatus.Add(sendEmail);
                    }
                }
                return Result.Success<List<EmailStatusDto>>(EmailStatus,"Email Send  Successfully");
            }
            catch (Exception ex)
            {
                throw;
            }
            
            }
        private async Task<Result<string>> QrCodeGenerator(string Uuid)
        {

            string baseUrl = _configuration["QrCodeUrl"] ?? string.Empty;
            var documentDetail = await _unitOfWork.DocumentDetail.GetByUuIdAsync(Uuid);
            if (documentDetail?.LongId is null)
            {
                return Result.Failure<string>(new Error("DocumentDetail.NotFound", "Document detail not found"));
            }
            string qrCodeString = $"{baseUrl}{Uuid}/share/{documentDetail.LongId}";
            var qrCode = _qrCodeService.GenerateQrCodeBase64(qrCodeString);
            return qrCode;
        }
    }
}
