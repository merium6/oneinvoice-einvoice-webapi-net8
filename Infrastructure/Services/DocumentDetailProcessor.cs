using Application.Abstractions.ThirdParty.LhdnService;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DocumentDetailProcessor
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInvoiceService _invoiceService;
        public DocumentDetailProcessor(IUnitOfWork unitOfWork, IInvoiceService invoiceService)
        {
            _unitOfWork = unitOfWork;
            _invoiceService = invoiceService;
        }
        public async Task ProcessDocumentDetail(Invoice invoice, DocumentDetailsResponse getDocumentDetail,int documentSubmissionId)
        {
            var documentDetailUpdate = new Domain.Entities.DocumentDetail(
                                        getDocumentDetail.Uuid,
                                        getDocumentDetail.SubmissionUid,
                                        getDocumentDetail.InternalId,
                                        getDocumentDetail.TypeName,
                                        getDocumentDetail.TypeVersionName,
                                        getDocumentDetail.IssuerTin,
                                        getDocumentDetail.IssuerName,
                                        getDocumentDetail.ReceiverId,
                                        getDocumentDetail.ReceiverName,
                                        getDocumentDetail.DateTimeIssued,
                                        getDocumentDetail.DateTimeReceived,
                                        getDocumentDetail.DateTimeValidated,
                                        getDocumentDetail.TotalExcludingTax,
                                        getDocumentDetail.TotalDiscount,
                                        getDocumentDetail.TotalNetAmount,
                                        getDocumentDetail.TotalPayableAmount,
                                        getDocumentDetail.Status,
                                        getDocumentDetail.CancelDateTime,
                                        getDocumentDetail.RejectRequestDateTime,
                                        getDocumentDetail.DocumentStatusReason,
                                        getDocumentDetail.CreatedByUserId,
                                        documentSubmissionId,//documentDetail.DocumentSubmissionId,
                                        getDocumentDetail.Status,
                                        getDocumentDetail.LongId
            );

            await _unitOfWork.DocumentDetail.AddAsync(documentDetailUpdate);
            await _unitOfWork.SaveChangesAsync();
            var errorMapping = await ProcesInvoiceResponseErrors(getDocumentDetail);
            var validationStepResults = CreateValidationStepResult(getDocumentDetail, errorMapping, documentDetailUpdate.Id);
            await _unitOfWork.ValidationStepResult.AddRangeAsync(validationStepResults);
            await _unitOfWork.SaveChangesAsync();
        }
        private async Task<Dictionary<string, InvoiceResponseError>> ProcesInvoiceResponseErrors(DocumentDetailsResponse getDocumentDetail)
        {
            
            var invoiceResponseErrors = new List<Domain.Entities.InvoiceResponseError>();
            var errorMapping = new Dictionary<string, InvoiceResponseError>();
            foreach (var validationStep in getDocumentDetail.ValidationResults?.ValidationSteps ?? new())
            {
                InvoiceResponseError? invoiceResponseError = null;
                if (validationStep.Error != null)
                {
                    var invoiceResponsevalidationError = new InvoiceResponseError(
                   string.IsNullOrWhiteSpace(validationStep.Error.ErrorCode) ? "Unknown Error Code" : validationStep.Error.ErrorCode,
                   string.IsNullOrWhiteSpace(validationStep.Error.Error) ? "Unknown Error" : validationStep.Error.Error,
                   string.IsNullOrWhiteSpace(validationStep.Error.ErrorMS) ? "Unknown Error Message" : validationStep.Error.ErrorMS,
                   validationStep.Error.PropertyName,
                   validationStep.Error.PropertyPath,
                   null,
                   null

                   );
                    invoiceResponseError =_invoiceService.MapError(invoiceResponsevalidationError);
                    _invoiceService.AddErrorToList(invoiceResponseError, invoiceResponseErrors);
                    errorMapping[validationStep.Name] = invoiceResponseError;
                }
            }
            await _unitOfWork.InvoiceResponseError.AddRangeAsync(invoiceResponseErrors);
            await _unitOfWork.SaveChangesAsync();
            return errorMapping;
        }
        private List<Domain.Entities.ValidationStepResult> CreateValidationStepResult(DocumentDetailsResponse getDocumentDetail, Dictionary<string, InvoiceResponseError> errorMapping, int documentDetailId)
        {
            var validationStepResults = new List<Domain.Entities.ValidationStepResult>();
            foreach (var validationStep in getDocumentDetail.ValidationResults?.ValidationSteps ?? new())
            {
                errorMapping.TryGetValue(validationStep.Name, out var error);

                var validationStepResult = new Domain.Entities.ValidationStepResult(
                    validationStep.Name,
                    validationStep.Status,
                    error?.Id,// here you add id of error self join table
                    documentDetailId//documentDetail.Id
                    );
                validationStepResults.Add(validationStepResult);
            }
            return validationStepResults;
        }
    }
}
