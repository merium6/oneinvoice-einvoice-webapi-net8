using Application.Abstractions.ThirdParty.LhdnService;
using Application.Common.Interfaces;
using Application.Common.Settings;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DocumentSyncService : IDocumentSyncService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILhdnService _lhdnService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInvoiceService _invoiceService;
        public DocumentSyncService(IHttpClientFactory httpClientFactory,
            ILhdnService lhdnService
            , IUnitOfWork unitOfWork,
IInvoiceService invoiceService)
        //IOptions<DocumentSyncSettings> options)
        {
            _httpClientFactory = httpClientFactory;
            _lhdnService = lhdnService;
            _unitOfWork = unitOfWork;
            _invoiceService = invoiceService;
        }
        public async Task CallGetDocumentDetailAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var submittedInvoices = await _unitOfWork.InvoiceTracking.GetInvoiceByStatus();
                //var existinginvoice = await _unitOfWork.Invoices.GetInvoiceByStatus();
                foreach (var submittedInvoice in submittedInvoices.ToList())
                {
                    //// Fetch supplier information from the unit of work
                    var supplier = await _unitOfWork.Companies.GetByIdAsync(submittedInvoice.SupplierId);
                    var clientId = supplier.ClientId;
                    var clientSecret = supplier.SecretId;


                    // Step 2: Get access token using the retrieved clientId and clientSecret
                    var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);
                    var uuid = submittedInvoice.Uuid;
                    //var invoice = await _unitOfWork.Invoices.GetByAnyAsync(submittedInvoice.Id, null, null);
                    //var documentSubmission = _unitOfWork.DocumentSubmission.GetByIdAsync(invoice.DocumentSubmissions);
                    if (submittedInvoice.Invoice != null)
                    {
                        DocumentDetailsResponse? getDocumentDetail = null;
                        Domain.Entities.DocumentDetail? documentDetail1 = null;
                        foreach (var item in submittedInvoice.Invoice.DocumentSubmissions.ToList())
                        {
                            var documentSubmissions = await _unitOfWork.DocumentSubmission.GetByIdAsync(item.Id);
                            if (documentSubmissions != null)
                            {
                                var documentDetails = await _unitOfWork.DocumentDetail.GetByDocumentSubmissionId(item.Id);
                                if (documentDetails.Count > 0)
                                {
                                    foreach (var documentDetail in documentDetails.ToList())
                                    {
                                        getDocumentDetail = await _lhdnService.GetDocumentDetailsAsync(accessTokenResponse.AccessToken, documentDetail.Uuid);
                                        if (getDocumentDetail != null)
                                        {
                                            var processor = new DocumentDetailProcessor(_unitOfWork, _invoiceService);
                                            await processor.ProcessDocumentDetail(submittedInvoice.Invoice, getDocumentDetail, documentSubmissions.Id);


                                            ////Update Invoice tracking record
                                            var documentSubmission = new DocumentSubmission(

                                                //item.Id,
                                                getDocumentDetail.SubmissionUid,
                                                item.InvoiceId,
                                                item.DocumentCount,
                                                //getDocumentDetail.Status,
                                                item.CreatedBy,
                                                item.ErrorMessage
                                                //item.DateTimeReceived,
                                                //item.DateTimeValidated
                                                );
                                            await _unitOfWork.DocumentSubmission.AddAsync(documentSubmission);
                                            var invoiceTracking = new InvoiceTracking(

                                                getDocumentDetail.InternalId,
                                                submittedInvoice.SupplierId,
                                                submittedInvoice.Invoice.Id,
                                                getDocumentDetail.Status,
                                                getDocumentDetail.SubmissionUid,
                                                getDocumentDetail.Uuid
                                                );
                                            await _unitOfWork.InvoiceTracking.AddAsync(invoiceTracking);
                                            submittedInvoice.SetLhdnDetails(getDocumentDetail.Uuid, getDocumentDetail.Status, getDocumentDetail.SubmissionUid);
                                            await _unitOfWork.SaveChangesAsync();
                                        }
                                    }

                                }
                                else
                                {
                                    getDocumentDetail = await _lhdnService.GetDocumentDetailsAsync(accessTokenResponse.AccessToken, submittedInvoice.Uuid);
                                    if (getDocumentDetail != null)
                                    {
                                        var processor = new DocumentDetailProcessor(_unitOfWork, _invoiceService);
                                        await processor.ProcessDocumentDetail(submittedInvoice.Invoice, getDocumentDetail, documentSubmissions.Id);


                                        ////Update Invoice tracking record
                                        var documentSubmission = new DocumentSubmission(

                                            getDocumentDetail.SubmissionUid,
                                            item.InvoiceId,
                                            item.DocumentCount,
                                            item.CreatedBy,
                                            item.ErrorMessage
                                            );
                                        await _unitOfWork.DocumentSubmission.AddAsync(documentSubmission);
                                        var invoiceTracking = new InvoiceTracking(

                                            getDocumentDetail.InternalId,
                                            submittedInvoice.SupplierId,
                                            submittedInvoice.Invoice.Id,
                                            getDocumentDetail.Status,
                                            getDocumentDetail.SubmissionUid,
                                            getDocumentDetail.Uuid
                                            );
                                        await _unitOfWork.InvoiceTracking.AddAsync(invoiceTracking);
                                        //submittedInvoice.SetLhdnDetails(getDocumentDetail.Uuid, getDocumentDetail.Status, getDocumentDetail.SubmissionUid);
                                        await _unitOfWork.SaveChangesAsync();
                                    }
                                }
                            }
                        }
                        submittedInvoice.Invoice.SetInvoiceLhdnStatus(getDocumentDetail.Status);
                        _unitOfWork.Invoices.Update(submittedInvoice.Invoice);
                        await _unitOfWork.SaveChangesAsync();

                    }
                }
                //foreach (var submittedInvoice in submittedInvoices.ToList())
                //{
                //    //// Fetch supplier information from the unit of work
                //    var supplier = await _unitOfWork.Companies.GetByIdAsync(submittedInvoice.SupplierId);
                //    var clientId = supplier.ClientId;
                //    var clientSecret = supplier.SecretId;


                //    // Step 2: Get access token using the retrieved clientId and clientSecret
                //    var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);
                //    var uuid = submittedInvoice.Uuid;
                //    //var invoice = await _unitOfWork.Invoices.GetByAnyAsync(submittedInvoice.Id, null, null);
                //    //var documentSubmission = _unitOfWork.DocumentSubmission.GetByIdAsync(invoice.DocumentSubmissions);
                //    if (submittedInvoice.Invoice != null)
                //    {
                //        DocumentDetailsResponse? getDocumentDetail = null;
                //        Domain.Entities.DocumentDetail? documentDetail1 = null;
                //        foreach (var item in submittedInvoice.Invoice.DocumentSubmissions.ToList())
                //        {
                //            var documentSubmissions = await _unitOfWork.DocumentSubmission.GetByIdAsync(item.Id);
                //            if (documentSubmissions != null)
                //            {
                //                var documentDetails = await _unitOfWork.DocumentDetail.GetByDocumentSubmissionId(item.Id);
                //                if (documentDetails.Count > 0)
                //                {
                //                    foreach (var documentDetail in documentDetails.ToList())
                //                    {
                //                        getDocumentDetail = await _lhdnService.GetDocumentDetailsAsync(accessTokenResponse.AccessToken, documentDetail.Uuid);
                //                        if (getDocumentDetail != null)
                //                        {
                //                            var processor = new DocumentDetailProcessor(_unitOfWork, _invoiceService);
                //                            await processor.ProcessDocumentDetail(submittedInvoice.Invoice, getDocumentDetail, documentSubmissions.Id);


                //                            ////Update Invoice tracking record
                //                            var documentSubmission = new DocumentSubmission(

                //                                //item.Id,
                //                                getDocumentDetail.SubmissionUid,
                //                                item.InvoiceId,
                //                                item.DocumentCount,
                //                                //getDocumentDetail.Status,
                //                                item.CreatedBy,
                //                                item.ErrorMessage
                //                                //item.DateTimeReceived,
                //                                //item.DateTimeValidated
                //                                );
                //                            await _unitOfWork.DocumentSubmission.AddAsync(documentSubmission);
                //                            var invoiceTracking = new InvoiceTracking(

                //                                getDocumentDetail.InternalId,
                //                                submittedInvoice.SupplierId,
                //                                submittedInvoice.Invoice.Id,
                //                                getDocumentDetail.Status,
                //                                getDocumentDetail.SubmissionUid,
                //                                getDocumentDetail.Uuid
                //                                );
                //                            await _unitOfWork.InvoiceTracking.AddAsync(invoiceTracking);
                //                            submittedInvoice.SetLhdnDetails(getDocumentDetail.Uuid, getDocumentDetail.Status, getDocumentDetail.SubmissionUid);
                //                            await _unitOfWork.SaveChangesAsync();
                //                        }
                //                    }

                //                }
                //                else
                //                {
                //                    getDocumentDetail = await _lhdnService.GetDocumentDetailsAsync(accessTokenResponse.AccessToken, submittedInvoice.Uuid);
                //                    if (getDocumentDetail != null)
                //                    {
                //                        var processor = new DocumentDetailProcessor(_unitOfWork, _invoiceService);
                //                        await processor.ProcessDocumentDetail(submittedInvoice.Invoice, getDocumentDetail, documentSubmissions.Id);


                //                        ////Update Invoice tracking record
                //                        var documentSubmission = new DocumentSubmission(

                //                            getDocumentDetail.SubmissionUid,
                //                            item.InvoiceId,
                //                            item.DocumentCount,
                //                            item.CreatedBy,
                //                            item.ErrorMessage
                //                            );
                //                        await _unitOfWork.DocumentSubmission.AddAsync(documentSubmission);
                //                        var invoiceTracking = new InvoiceTracking(

                //                            getDocumentDetail.InternalId,
                //                            submittedInvoice.SupplierId,
                //                            submittedInvoice.Invoice.Id,
                //                            getDocumentDetail.Status,
                //                            getDocumentDetail.SubmissionUid,
                //                            getDocumentDetail.Uuid
                //                            );
                //                        await _unitOfWork.InvoiceTracking.AddAsync(invoiceTracking);
                //                        submittedInvoice.SetLhdnDetails(getDocumentDetail.Uuid, getDocumentDetail.Status, getDocumentDetail.SubmissionUid);
                //                        await _unitOfWork.SaveChangesAsync();
                //                    }
                //                }
                //            }
                //        }
                //        if (getDocumentDetail != null)
                //        {
                //            submittedInvoice.Invoice.SetInvoiceLhdnStatus(getDocumentDetail.Status);
                //            _unitOfWork.Invoices.Update(submittedInvoice.Invoice);
                //            await _unitOfWork.SaveChangesAsync();
                //        }

                //    }
                //}
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
