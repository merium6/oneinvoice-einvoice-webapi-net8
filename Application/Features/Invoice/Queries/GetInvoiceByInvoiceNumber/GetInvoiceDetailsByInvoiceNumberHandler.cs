using Application.Abstractions.Messaging;
using Application.Common.EmailTemplate;
using Application.Common.Interfaces;
using Application.Features.Invoice.Queries.GetInvoiceDetailsQuery.Dtos;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceByInvoiceNumber
{
    public class GetInvoiceDetailsByInvoiceNumberHandler : IQueryHandler<GetInvoiceDetailsBYInvoiceNumberQuery, byte[]>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISendEmail _emailSender;
        private readonly IPdfTemplate _template;
        private readonly IConfiguration _configuration;
        private readonly IQrCodeService _qrCodeService;
        public GetInvoiceDetailsByInvoiceNumberHandler(IUnitOfWork unitOfWork, ISendEmail emailSender, IPdfTemplate template, IConfiguration configuration, IQrCodeService qrCodeService)
        {
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
            _template = template;
            _configuration = configuration;
            _qrCodeService = qrCodeService;
        }

        public async Task<Result<byte[]>> Handle(GetInvoiceDetailsBYInvoiceNumberQuery request, CancellationToken cancellationToken)
        {
            //Fetch All data to Generate Pdf
            var Invoice = await _unitOfWork.Invoices.GetInvoiceNumberAsync(request.InvoiceNumber,request.SupplierId);
            var InvoiceLineItems = await _unitOfWork.Invoices.GetByInvoiceIdAsync(Invoice.Id);
            var DocSubmissionData = await _unitOfWork.Invoices.GetSubmitedDocByInvoiceIdAsync(Invoice.Id);
            // Generate QrCode For Pdf
            if(Invoice.Uuid == null)
            {
                return Result.Failure<byte[]>(new Error("Uuid.NotFound", "Uuid is  Required."));
            }
            var qrCode = await QrCodeGenerator(Invoice.Uuid);

            var PDfData = await AddPdfData.AddData(Invoice, InvoiceLineItems,DocSubmissionData);
            // Generate Pdf
            var pdf = await _template.GeneratePdfTemplate(PDfData, qrCode.Value);
            // Send Email With Pdf
           // await _emailSender.SendEmailWithAttachment(pdf.PdfBytes, pdf.FileName, PDfData.BuyerEmail, pdf.EmailSubject, pdf.EmailBody);
            return pdf.PdfBytes;
        }
        private async Task<Result<string>> QrCodeGenerator(string Uuid)
        {
            try {
                string baseUrl = _configuration["QrCodeUrl"] ?? string.Empty;
                var documentDetail = await _unitOfWork.DocumentDetail.GetByUuIdAsync(Uuid);
                if (documentDetail?.LongId is null)
                {
                    return Result.Failure<string>(new Error("DocumentDetail.NotFound", "Document detail not found"));
                }
                string qrCodeString = $"{baseUrl}{Uuid}/share/{documentDetail.LongId}";
                var qrCode = _qrCodeService.GenerateQrCodeBase64(qrCodeString);
                return qrCode;
            }catch(Exception ex)
            {
                throw;
            }
            }
    }
}