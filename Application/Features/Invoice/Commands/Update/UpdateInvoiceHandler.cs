using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Application.Abstractions.ThirdParty.LhdnService.Helpers;
using Application.Features.Invoice.Commands.Create.Dtos;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RejectedDocument = Domain.Entities.RejectedDocument;

namespace Application.Features.Invoice.Commands.Update;

internal sealed class UpdateInvoiceHandler : ICommandHandler<UpdateInvoiceCommand>
{
    private readonly ILhdnService _lhdnService;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateInvoiceHandler(ILhdnService lhdnService, IUnitOfWork unitOfWork)
    {
        _lhdnService = lhdnService;
        _unitOfWork = unitOfWork;
        
    }
    public async Task<Result> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        try
        {
            //check the existing invoice
            var existingInvoice = await _unitOfWork.Invoices.GetInvoiceByInvoiceNumberAsync(request.InvoiceNumber);
            if (existingInvoice == null)
            {
                // Step 1: Create Buyer Address
                var buyerAddress = new Domain.Entities.Address(request.Buyer.BuyerAddress1, request.Buyer.BuyerAddress2, request.Buyer.BuyerAddress3, request.Buyer.BuyerPostalZone, request.Buyer.BuyerCityName, request.Buyer.BuyerStateId, request.Buyer.BuyerCountryId);
                await _unitOfWork.Address.AddAsync(buyerAddress);
                await _unitOfWork.SaveChangesAsync();

                // Step 2: Create Buyer with Address ID
                var buyer = new Buyer(request.Buyer.BuyerName, request.Buyer.BuyerTIN, request.Buyer.BuyerIdentificationNumber, request.Buyer.BuyerIDType, request.Buyer.BuyerSSTRegistrationNumber, request.Buyer.BuyerEmail, buyerAddress.Id, request.Buyer.BuyerContactNumber);
                await _unitOfWork.Buyers.AddAsync(buyer);
                await _unitOfWork.SaveChangesAsync();

                // Step 3: Optionally create Shipping Recipient Address (if data is provided)
                int? shippingRecipientAddressId = null;
                if (request.ShippingRecipientAddress1 != null)  // Check if shipping recipient data is provided
                {
                    var shippingRecipientAddress = new Domain.Entities.Address(request.ShippingRecipientAddress1, request.ShippingRecipientAddress2, request.ShippingRecipientAddress3, request.ShippingRecipientPostalZone, request.ShippingRecipientCityName, (int)request.ShippingRecipientStateId, (int)request.ShippingRecipientCountryId);
                    await _unitOfWork.Address.AddAsync(shippingRecipientAddress);
                    await _unitOfWork.SaveChangesAsync();
                    shippingRecipientAddressId = shippingRecipientAddress.Id;  // Store the address ID if created
                }

                // Step 4: Create Invoice
                var invoice = new Domain.Entities.Invoice(
                request.InvoiceNumber,
                buyer.Id, // Using newly created buyer ID
                request.SupplierId,
                request.TotalAmount,
                request.InvoiceVersion,
                request.InvoiceTypeCodeId,
                request.IssueDate,
                request.IssueTime,
                request.DigitalSignature,
                request.CurrencyCodeId,
                request.CurrencyExchangeRate,
                request.BillingFrequency,
                request.BillingPeriodStart,
                request.BillingPeriodEnd,
                request.PaymentModeId,
                request.SupplierBankAccount,
                request.PaymentTerms,
                request.PrePaymentAmount,
                request.PrePaymentDate,
                request.PrePaymentTime,
                request.PrePaymentReference,
                request.BillReferenceNumber,
                request.TotalExcludingTax,
                request.TotalIncludingTax,
                request.TotalPayableAmount,
                request.TotalNetAmount,
                request.TotalDiscountValue,
                request.TotalFeeChargeAmount,
                request.TotalTaxAmount,
                request.RoundingAmount,
                request.TotalTaxableAmount,
                request.TotalTaxAmountPerTaxType,
                request.TaxExemptionDetails,
                request.AmountExemptedFromTax,
                request.TaxTypeId,
                    request.InvoiceAdditionalDiscountAmount,
                    request.InvoiceAdditionalFeeAmount,
                    request.ShippingRecipientName,
                    shippingRecipientAddressId ?? 0,  // Using newly created shipping address ID or default to 0
                    request.ShippingRecipientTIN,
                    request.ShippingRecipientRegistrationNumber,
                request.CustomsFormReferenceNumber,
                request.Incoterms,
                    request.FreeTradeAgreementInfo,
                    request.CertifiedExporterAuthorizationNumber,
                    request.CustomsFormReferenceNumberK2,
                    request.OtherChargesDetails,
                    request.HasAdditionalCharges,
                    request.AdditionalChargesAmount,
                    request.AdditionalChargesReason
                );

                await _unitOfWork.Invoices.AddAsync(invoice);
                await _unitOfWork.SaveChangesAsync();

                // Step 5: Add Invoice Line Items
                foreach (var item in request.InvoiceLineItems)
                {
                    var invoiceLineItem = new InvoiceLineItem(
                        invoice.Id,
                        item.ClassificationCodeId,
                        item.Description,
                        item.UnitPrice,
                        item.TaxTypeId,
                        item.TaxRate,
                        item.TaxAmount,
                        item.TaxExemptionDetails,
                        item.AmountExemptedFromTax,
                        item.Subtotal,
                        item.TotalExcludingTax,
                        item.Quantity,
                        item.UnitMeasurementId,
                        item.DiscountRate,
                        item.DiscountAmount,
                        item.FeeChargeRate,
                        item.FeeChargeAmount,
                        item.ProductTariffCode,
                        item.CountryId
                    );
                    await _unitOfWork.InvoiceLineItems.AddAsync(invoiceLineItem);
                }

                await _unitOfWork.SaveChangesAsync();



                //// Fetch supplier information from the unit of work
                var supplier = await _unitOfWork.Companies.GetByIdAsync(invoice.SupplierId);

                // Map Supplier Address from the supplier entity
                var supplierAddress = new AddressDto
                {
                    AddressLine0 = supplier?.SupplierAddress?.Address1 ?? string.Empty,
                    AddressLine1 = supplier?.SupplierAddress?.Address2 ?? string.Empty,
                    AddressLine2 = supplier?.SupplierAddress?.Address3 ?? string.Empty,
                    PostalZone = supplier?.SupplierAddress?.PostalZone ?? string.Empty,
                    City = supplier?.SupplierAddress?.CityName ?? string.Empty,
                    State = supplier?.SupplierAddress?.State?.Code ?? string.Empty,
                    Country = supplier?.SupplierAddress?.Country?.Code ?? string.Empty
                };

                // Map Supplier DTO from the supplier entity
                var supplierDto = new SupplierDto
                {
                    Name = supplier?.SupplierName,
                    Tin = supplier?.SupplierTIN,
                    RegistrationNumber = supplier?.SupplierRegistrationNumber,
                    SstRegistrationNumber = supplier?.SupplierSSTNumber,
                    TourismTaxRegistrationNumber = supplier?.SupplierTourismTaxNumber,
                    Email = supplier?.SupplierEmail,
                    MsicCode = supplier?.MSICCode?.Code ?? string.Empty,
                    BusinessActivityDescription = supplier?.SupplierBusinessActivity,
                    ContactNumber = supplier?.SupplierContactNumber,
                    Address = supplierAddress
                };


                // Map Buyer Address
                var buyerAddressDto = new AddressDto
                {
                    AddressLine0 = buyer.Address?.Address1 ?? string.Empty,
                    AddressLine1 = buyer.Address?.Address2 ?? string.Empty,
                    AddressLine2 = buyer.Address?.Address3 ?? string.Empty,
                    PostalZone = buyer.Address?.PostalZone ?? string.Empty,
                    City = buyer.Address?.CityName ?? string.Empty,
                    State = buyer.Address?.State?.Code ?? string.Empty,
                    Country = buyer.Address?.Country?.Code ?? string.Empty
                };

                // Map Buyer DTO
                var buyerDto = new BuyerDto
                {
                    Name = buyer.Name,
                    Tin = buyer.TIN,
                    RegistrationNumber = buyer.IdentificationNumber,
                    SstRegistrationNumber = buyer.SSTRegistrationNumber,
                    Email = buyer.Email ?? string.Empty,
                    ContactNumber = buyer.ContactNumber,
                    Address = buyerAddressDto
                };

                // Map Invoice Line Items with a loop
                List<InvoiceLineItemDto> invoiceLineItemsDto = new List<InvoiceLineItemDto>();
                if (request.InvoiceLineItems != null)
                {
                    foreach (var item in request.InvoiceLineItems)
                    {
                        var classificationCode = item.ClassificationCodeId > 0
                               ? await _unitOfWork.ClassificationCode.GetByIdAsync(item.ClassificationCodeId)
                               : null;

                        var taxType = item.TaxTypeId > 0
                            ? await _unitOfWork.TaxType.GetByIdAsync(item.TaxTypeId)
                            : null;

                        var country = item.CountryId != null
                            ? await _unitOfWork.Countries.GetByIdAsync(item.CountryId.Value)
                            : null;

                        var currency = invoice.CurrencyCodeId > 0
                            ? await _unitOfWork.Currency.GetByIdAsync(invoice.CurrencyCodeId)
                            : null;

                        var unitmeasurement = item.UnitMeasurementId != null
                           ? await _unitOfWork.UnitMeasurement.GetByIdAsync((int)item.UnitMeasurementId)
                           : null;

                        var invoiceLineItemDto = new InvoiceLineItemDto
                        {
                            Classification = classificationCode?.Code ?? string.Empty,
                            Description = item.Description,
                            UnitPrice = new UnitPriceDto
                            {
                                Amount = (double)item.UnitPrice,
                                CurrencyId = currency?.Code ?? string.Empty
                            },
                            TaxType = taxType?.Code ?? string.Empty,
                            TaxRate = (double)(item.TaxRate ?? 0.0m),
                            TaxAmount = new TaxAmountDto
                            {
                                Amount = (double)item.TaxAmount,
                                CurrencyId = currency?.Code ?? string.Empty
                            },
                            TaxExemptionDetails = item.TaxExemptionDetails ?? string.Empty,
                            AmountExemptedFromTax = new AmountDto
                            {
                                Amount = (double)(item.AmountExemptedFromTax ?? 0.0m),
                                CurrencyId = currency?.Code ?? string.Empty
                            },
                            Subtotal = new SubtotalDto
                            {
                                Amount = (double)item.Subtotal,
                                CurrencyId = currency?.Code ?? string.Empty
                            },
                            TotalExcludingTax = new TotalExcludingTaxDto
                            {
                                Amount = (double)item.TotalExcludingTax,
                                CurrencyId = currency?.Code ?? string.Empty
                            },
                            Quantity = (double)item.Quantity,
                            Measurement = unitmeasurement?.Code ?? string.Empty,
                            Discount = new DiscountDto
                            {
                                Rate = (double)(item.DiscountRate ?? 0.0m),
                                Amount = new AmountDto
                                {
                                    Amount = (double)(item.DiscountAmount ?? 0.0m),
                                    CurrencyId = currency?.Code ?? string.Empty
                                },
                                //Reason = item.DiscountReason ?? string.Empty
                            },
                            FeeCharge = new FeeChargeDto
                            {
                                Rate = (double)(item.FeeChargeRate ?? 0.0m),
                                Amount = new AmountDto
                                {
                                    Amount = (double)(item.FeeChargeAmount ?? 0.0m),
                                    CurrencyId = currency?.Code ?? string.Empty
                                },
                                //Reason = item.FeeChargeReason ?? string.Empty
                            },
                            ProductTariffCode = item.ProductTariffCode ?? string.Empty,
                            CountryOfOrigin = country?.Code ?? string.Empty,
                        };
                        invoiceLineItemsDto.Add(invoiceLineItemDto);
                    }
                }

                var currencycode = invoice.CurrencyCodeId > 0
                           ? await _unitOfWork.Currency.GetByIdAsync(invoice.CurrencyCodeId)
                           : null;


                var einvoiceType = invoice.EInvoiceTypeId > 0
                           ? await _unitOfWork.EInvoiceType.GetByIdAsync(invoice.EInvoiceTypeId)
                           : null;

                var paymentMode = invoice.PaymentModeId > 0
                          ? await _unitOfWork.PaymentMode.GetByIdAsync((int)invoice.PaymentModeId)
                          : null;


                // Map the complete DTO
                var invoiceDto = new InvoiceDto
                {
                    Supplier = supplierDto,
                    Buyer = buyerDto,
                    EInvoiceVersion = invoice.InvoiceVersion,
                    EInvoiceTypeCode = einvoiceType?.Code ?? string.Empty,
                    EInvoiceNumber = invoice.InvoiceNumber,
                    EInvoiceDate = invoice.IssueDate.ToString("yyyy-MM-dd"),
                    EInvoiceTime = invoice.IssueTime.ToString(@"hh\:mm\:ss"),
                    IssuerDigitalSignature = invoice.DigitalSignature,
                    InvoiceCurrencyCode = currencycode?.Code ?? string.Empty,
                    CurrencyExchangeRate = (double)(invoice.CurrencyExchangeRate ?? 0.0m),
                    FrequencyOfBilling = invoice.BillingFrequency ?? string.Empty,
                    BillingPeriodStartDate = invoice.BillingPeriodStart?.ToString("yyyy-MM-dd") ?? string.Empty,
                    BillingPeriodEndDate = invoice.BillingPeriodEnd?.ToString("yyyy-MM-dd") ?? string.Empty,
                    InvoiceLineItems = invoiceLineItemsDto,
                    PaymentMode = paymentMode?.Name ?? string.Empty,
                    SupplierBankAccountNumber = invoice.SupplierBankAccount ?? string.Empty,
                    PaymentTerms = invoice.PaymentTerms ?? string.Empty,
                    PrePayment = new PrePaymentDto
                    {
                        Amount = (double)(invoice.PrePaymentAmount ?? 0.0m),
                        Date = invoice.PrePaymentDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                        Time = invoice.PrePaymentTime?.ToString(@"hh\:mm\:ss") ?? string.Empty,
                        ReferenceNumber = invoice.PrePaymentReference ?? string.Empty
                    },
                    BillReferenceNumber = invoice.BillReferenceNumber ?? string.Empty,
                    Totals = new TotalsDto
                    {
                        ExcludingTax = (double)invoice.TotalExcludingTax,
                        IncludingTax = (double)invoice.TotalIncludingTax,
                        PayableAmount = (double)invoice.TotalPayableAmount,
                        NetAmount = (double)(invoice.TotalNetAmount ?? 0.0m),
                        DiscountValue = (double)(invoice.TotalDiscountValue ?? 0.0m),
                        FeeChargeAmount = (double)(invoice.TotalFeeChargeAmount ?? 0.0m),
                        TaxAmount = (double)invoice.TotalTaxAmount,
                        RoundingAmount = (double)(invoice.RoundingAmount ?? 0.0m),
                        TaxDetails = new TaxDetailsDto
                        {
                            TaxableAmountPerType = (double)(invoice.TotalTaxableAmount ?? 0.0m),
                            TaxAmountPerType = (double)(invoice.TotalTaxAmountPerTaxType ?? 0.0m),
                            TaxExemptionReason = invoice.TaxExemptionDetails ?? string.Empty,
                            AmountExemptedFromTax = (double)(invoice.AmountExemptedFromTax ?? 0.0m)
                        }
                    }
                };



                var currencyCode = invoice.CurrencyCodeId > 0
                           ? await _unitOfWork.Currency.GetByIdAsync(invoice.CurrencyCodeId)
                           : null;
                var einvoiceTypeCode = invoice.EInvoiceTypeId > 0
                           ? await _unitOfWork.EInvoiceType.GetByIdAsync(invoice.EInvoiceTypeId)
                           : null;

                var paymentModeCode = invoice.PaymentModeId > 0
                          ? await _unitOfWork.PaymentMode.GetByIdAsync((int)invoice.PaymentModeId)
                : null;
                var taxTypecode = request.TaxTypeId > 0
                            ? await _unitOfWork.TaxType.GetByIdAsync((int)request.TaxTypeId)
                            : null;

                // Map data from the CreateInvoiceCommand (request) into the InvoiceRequestDto
                var invoiceRequestDto = new InvoiceRequestDto
                {
                    // Header information
                    InvoiceNumber = request.InvoiceNumber,
                    IssueDate = request.IssueDate,
                    IssueTime = request.IssueTime,
                    InvoiceTypeCodeListVersionId = einvoiceTypeCode.Code, // adjust if a different property is needed
                                                                          // Assume you have a property for the type code value (if not, assign a default or compute it)
                    InvoiceTypeCodeValue = einvoiceTypeCode.Code,
                    CurrencyCode = currencyCode.Code,
                    BillingPeriodStart = (DateTime)request.BillingPeriodStart,
                    BillingPeriodEnd = (DateTime)request.BillingPeriodEnd,
                    BillReferenceNumber = request.BillReferenceNumber,

                    // Supplier (Seller) Details
                    SupplierTIN = supplier.SupplierTIN,
                    SupplierIdentificationNumber = supplier.SupplierRegistrationNumber, // or use SupplierId.ToString() if appropriate
                    SupplierCityName = supplier.SupplierAddress.CityName,
                    SupplierPostalZone = supplier.SupplierAddress.PostalZone,//Convert.ToInt32(supplier.SupplierAddress.PostalZone),
                    SupplierStateId = supplier.SupplierAddress.State.Code,//Convert.ToInt32(supplier.SupplierAddress.State.Code),
                    SupplierAddress = supplier.SupplierAddress.Address1,
                    SupplierCountryId = supplier.SupplierAddress.Country.Code,
                    SupplierName = supplier.SupplierName,
                    SupplierContactNumber = supplier.SupplierContactNumber,
                    SupplierEmail = supplier.SupplierEmail,
                    SupplierMISCCode = supplier.MSICCode.Code,
                    SupplierMiscName = supplier.MSICCode.Description,


                    // Buyer (Customer) Details
                    BuyerIdentificationNumber = request.Buyer.BuyerIdentificationNumber,
                    BuyerTin = request.Buyer.BuyerTIN,
                    IDType = request.Buyer.BuyerIDType,
                    BuyerCityName = request.Buyer.BuyerCityName,
                    BuyerPostalZone = request.Buyer.BuyerPostalZone,//(int)Convert.ToUInt32(request.Buyer.BuyerPostalZone),
                    BuyerStateId = buyer.Address.State.Code,
                    BuyerAddress1 = request.Buyer.BuyerAddress1,
                    BuyerCountryId = buyer.Address.Country.Code,
                    BuyerName = request.Buyer.BuyerName,
                    BuyerContactNumber = request.Buyer.BuyerContactNumber,
                    BuyerEmail = request.Buyer.BuyerEmail,

                    // Shipping Recipient Details (if provided)
                    ShippingRecipientTIN = request.ShippingRecipientTIN,
                    ShippingRecipientCityName = request.ShippingRecipientCityName,
                    ShippingRecipientPostalZone = request.ShippingRecipientPostalZone,//Convert.ToInt32(request.ShippingRecipientPostalZone),
                    ShippingRecipientStateId = request.ShippingRecipientStateId.ToString(),
                    ShippingRecipientAddress1 = request.ShippingRecipientAddress1,
                    ShippingRecipientCountryId = request.ShippingRecipientCountryId.ToString(),
                    ShippingRecipientName = request.ShippingRecipientName,

                    // Payment & PrePayment Details
                    PaymentModeId = paymentModeCode.Name,//Convert.ToInt32(paymentModeCode.Name),
                    SupplierBankAccount = request.SupplierBankAccount,
                    PaymentTerms = request.PaymentTerms,
                    PrePaymentReference = request.PrePaymentReference,
                    PrePaymentAmount = Convert.ToInt32(request.PrePaymentAmount),
                    PrePaymentDate = (DateTime)request.PrePaymentDate,
                    PrePaymentTime = (TimeSpan)request.PrePaymentTime,

                    // Tax and Monetary Totals
                    TotalTaxAmount = Convert.ToInt32(request.TotalTaxAmount),
                    TotalTaxableAmount = Convert.ToInt32(request.TotalTaxableAmount),
                    TaxTypeId = taxTypecode.Code,//Convert.ToInt32(taxTypecode.Code),
                    //TaxRate = request.TaxRate,
                    TaxExemptionDetails = request.TaxExemptionDetails,
                    TotalExcludingTax = Convert.ToInt32(request.TotalExcludingTax),
                    TotalIncludingTax = Convert.ToInt32(request.TotalIncludingTax),
                    InvoiceAdditionalDiscountAmount = Convert.ToInt32(request.InvoiceAdditionalDiscountAmount),
                    InvoiceAdditionalFeeAmount = Convert.ToInt32(request.InvoiceAdditionalFeeAmount),
                    RoundingAmount = Convert.ToInt32(request.RoundingAmount),
                    TotalPayableAmount = Convert.ToInt32(request.TotalPayableAmount),
                    TotalNetAmount = (double)request.TotalNetAmount,
                    TotalDiscountValue = (double)request.TotalDiscountValue,
                    TotalFeeChargeAmount = (double)request.TotalFeeChargeAmount,
                    TotalTaxAmountPerTaxType = (double)request.TotalTaxAmountPerTaxType,
                    AmountExemptedFromTax = (double)request.AmountExemptedFromTax,
                };


                // Map the Invoice Line Items using asynchronous database lookups for each field.
                var invoiceLineItemsDtos = new List<InvoiceLineItemsDto>();
                var random = new Random();
                foreach (var item in request.InvoiceLineItems)
                {
                    var classificationCode = item.ClassificationCodeId > 0
                         ? await _unitOfWork.ClassificationCode.GetByIdAsync(item.ClassificationCodeId)
                         : null;
                    var taxTypeDb = item.TaxTypeId > 0
                         ? await _unitOfWork.TaxType.GetByIdAsync(item.TaxTypeId)
                         : null;
                    var countryDb = item.CountryId != null
                         ? await _unitOfWork.Countries.GetByIdAsync(item.CountryId.Value)
                         : null;
                    var currencyDb = invoice.CurrencyCodeId > 0
                         ? await _unitOfWork.Currency.GetByIdAsync(invoice.CurrencyCodeId)
                         : null;
                    var unitmeasurementDb = item.UnitMeasurementId != null
                         ? await _unitOfWork.UnitMeasurement.GetByIdAsync((int)item.UnitMeasurementId)
                         : null;

                    var lineItemDto = new InvoiceLineItemsDto
                    {
                        // Use the provided line number or assign a random one if zero.
                        LineNumber = random.Next(1, 100000),
                        //LineNumber = item.LineNumber != 0 ? item.LineNumber : random.Next(1, 1000),
                        UnitMeasurement = unitmeasurementDb?.Code ?? item.UnitMeasurementId.ToString(),
                        Quantity = (int)item.Quantity,
                        CurrencyCode = currencyDb?.Code ?? "N/A",
                        Subtotal = Convert.ToDouble(item.Subtotal),
                        DiscountAmount = Convert.ToDouble(item.DiscountAmount),
                        DiscountRate = Convert.ToDouble(item.DiscountRate),
                        TaxAmount = Convert.ToDouble(item.TaxAmount),
                        TotalExcludingTax = Convert.ToDouble(item.TotalExcludingTax),
                        // For TaxTypeId, CountryId, and ClassificationCodeId, use the fetched values if available.
                        TaxTypeId = taxTypeDb.Code,
                        TaxRate = Convert.ToDouble(item.TaxRate),
                        TaxExemptionDetails = item.TaxExemptionDetails,
                        Description = item.Description,
                        CountryId = countryDb.Code,
                        ClassificationCodeId = classificationCode.Code,
                        UnitPrice = Convert.ToDouble(item.UnitPrice)
                    };

                    invoiceLineItemsDtos.Add(lineItemDto);
                }

                invoiceRequestDto.InvoiceLineItems = invoiceLineItemsDtos;

                // Now, create an instance of the InvoiceMapper and map the DTO into the InvoiceXmlDto.
                var mapper = new InvoiceMapper();
                InvoiceXmlDto invoiceXmlDto = mapper.MapToInvoiceXmlDto(invoiceRequestDto);


                // Call DocumentProcessor to process the document into Base64 and hash
                List<DocumentSubmissionRequest> documentRequest = DocumentProcessor.ProcessDocument(invoiceXmlDto, "XML", invoiceDto.EInvoiceNumber);

                var clientId = supplier.ClientId;
                var clientSecret = supplier.SecretId;


                // Step 2: Get access token using the retrieved clientId and clientSecret
                var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);


                // Call the SubmitDocumentsAsync method
                var submitResponse = await _lhdnService.SubmitDocumentsAsync(accessTokenResponse.AccessToken, documentRequest);

                /// Here you check if the submission response indicates any rejections.
                var submissionUid = submitResponse.SubmissionUID;
                var getInvoice = await _unitOfWork.Invoices.GetInvoiceByInvoiceNumberAsync(request.InvoiceNumber);
                //Accepted documents
                if (submitResponse.AcceptedDocuments != null && submitResponse.AcceptedDocuments.Any())
                {
                    foreach (var accepted in submitResponse.AcceptedDocuments)
                    {
                        var documentSubmission = new DocumentSubmission
                        (
                            submissionUid,

                            getInvoice.Id // invoiceId
                            , submitResponse.AcceptedDocuments.Count //documentCount
                            //, "Test" //createdByUserId
                            //, null //errorMessage
                            );
                        await _unitOfWork.DocumentSubmission.AddAsync(documentSubmission);
                    }
                }
                // Handle reject documents
                if (submitResponse.RejectedDocuments != null && submitResponse.RejectedDocuments.Any())
                {
                    foreach (var rejected in submitResponse.RejectedDocuments)
                    {
                        var reason = rejected.Error?.Message.ToLower();
                        if (reason != null)
                        {
                            if (reason.Contains("tin"))
                            {

                            }
                            else if (reason.Contains("Classification"))
                            {

                            }
                        }
                        var rejectDocuments = new RejectedDocument(
                             (int)Convert.ToInt32(submissionUid) //documentSubmissionID
                            , (int)Convert.ToInt32(submissionUid) //submissionId
                            , null // errorId
                            , DateTime.UtcNow, //dateTimeRecieved
                            DateTime.UtcNow //dateTimeRejected
                            );
                        await _unitOfWork.RejectedDocument.AddAsync(rejectDocuments);
                    }
                }
                //await _context.savechagesAsync();
                // Even if there are rejections, the invoice is created.
                bool submissionSuccessful = submitResponse != null
                && (submitResponse.RejectedDocuments == null || !submitResponse.RejectedDocuments.Any());

                var resultDto = new InvoiceSubmissionResultDto
                {
                    InvoiceId = invoice.Id,
                    SubmissionSuccessful = submissionSuccessful,
                    SubmissionResponse = submitResponse
                };

                if (submissionSuccessful)
                {
                    return Result.Success(resultDto, "Invoice created and documents submitted successfully.");
                }
                else
                {
                    // You can log the errors and return a success for invoice creation but with a warning message.
                    return Result.Success(resultDto, "Invoice created, but document submission encountered errors.");
                }
            }
            else
            {
                // Step 1: Create Buyer Address
                var buyerAddress = new Domain.Entities.Address(request.Buyer.BuyerAddress1, request.Buyer.BuyerAddress2, request.Buyer.BuyerAddress3, request.Buyer.BuyerPostalZone, request.Buyer.BuyerCityName, request.Buyer.BuyerStateId, request.Buyer.BuyerCountryId);
                await _unitOfWork.Address.AddAsync(buyerAddress);
                await _unitOfWork.SaveChangesAsync();

                // Step 2: Create Buyer with Address ID
                var buyer = new Buyer(request.Buyer.BuyerName, request.Buyer.BuyerTIN, request.Buyer.BuyerIdentificationNumber, request.Buyer.BuyerIDType, request.Buyer.BuyerSSTRegistrationNumber, request.Buyer.BuyerEmail, buyerAddress.Id, request.Buyer.BuyerContactNumber);
                await _unitOfWork.Buyers.AddAsync(buyer);
                await _unitOfWork.SaveChangesAsync();

                // Step 3: Optionally create Shipping Recipient Address (if data is provided)
                int? shippingRecipientAddressId = null;
                if (request.ShippingRecipientAddress1 != null)  // Check if shipping recipient data is provided
                {
                    var shippingRecipientAddress = new Domain.Entities.Address(request.ShippingRecipientAddress1, request.ShippingRecipientAddress2, request.ShippingRecipientAddress3, request.ShippingRecipientPostalZone, request.ShippingRecipientCityName, (int)request.ShippingRecipientStateId, (int)request.ShippingRecipientCountryId);
                    await _unitOfWork.Address.AddAsync(shippingRecipientAddress);
                    await _unitOfWork.SaveChangesAsync();
                    shippingRecipientAddressId = shippingRecipientAddress.Id;  // Store the address ID if created
                }

                // Step 4: Create Invoice
                var invoice = new Domain.Entities.Invoice(
                existingInvoice.Id,
                request.InvoiceNumber,
                buyer.Id, // Using newly created buyer ID
                request.SupplierId,
                request.TotalAmount,
                request.InvoiceVersion,
                request.InvoiceTypeCodeId,
                request.IssueDate,
                request.IssueTime,
                request.DigitalSignature,
                request.CurrencyCodeId,
                request.CurrencyExchangeRate,
                request.BillingFrequency,
                request.BillingPeriodStart,
                request.BillingPeriodEnd,
                request.PaymentModeId,
                request.SupplierBankAccount,
                request.PaymentTerms,
                request.PrePaymentAmount,
                request.PrePaymentDate,
                request.PrePaymentTime,
                request.PrePaymentReference,
                request.BillReferenceNumber,
                request.TotalExcludingTax,
                request.TotalIncludingTax,
                request.TotalPayableAmount,
                request.TotalNetAmount,
                request.TotalDiscountValue,
                request.TotalFeeChargeAmount,
                request.TotalTaxAmount,
                request.RoundingAmount,
                request.TotalTaxableAmount,
                request.TotalTaxAmountPerTaxType,
                request.TaxExemptionDetails,
                    request.AmountExemptedFromTax,
                    request.TaxTypeId,
                    request.InvoiceAdditionalDiscountAmount,
                request.InvoiceAdditionalFeeAmount,
                    request.ShippingRecipientName,
                    shippingRecipientAddressId ?? 0,  // Using newly created shipping address ID or default to 0
                    request.ShippingRecipientTIN,
                    request.ShippingRecipientRegistrationNumber,
                request.CustomsFormReferenceNumber,
                    request.Incoterms,
                    request.FreeTradeAgreementInfo,
                    request.CertifiedExporterAuthorizationNumber,
                request.CustomsFormReferenceNumberK2,
                    request.OtherChargesDetails,
                    request.HasAdditionalCharges,
                    request.AdditionalChargesAmount,
                    request.AdditionalChargesReason
                );

                _unitOfWork.Invoices.Update(invoice);
                await _unitOfWork.SaveChangesAsync();

                // Step 5: Add Invoice Line Items
                foreach (var item in request.InvoiceLineItems)
                {
                    var invoiceLineItem = new InvoiceLineItem(
                        invoice.Id,
                        item.ClassificationCodeId,
                        item.Description,
                        item.UnitPrice,
                        item.TaxTypeId,
                        item.TaxRate,
                        item.TaxAmount,
                        item.TaxExemptionDetails,
                        item.AmountExemptedFromTax,
                        item.Subtotal,
                        item.TotalExcludingTax,
                        item.Quantity,
                        item.UnitMeasurementId,
                        item.DiscountRate,
                        item.DiscountAmount,
                        item.FeeChargeRate,
                        item.FeeChargeAmount,
                        item.ProductTariffCode,
                        item.CountryId
                    );
                    _unitOfWork.InvoiceLineItems.AddAsync(invoiceLineItem);
                }

                await _unitOfWork.SaveChangesAsync();
                // invoice already created submit the document
                // Fetch supplier information from the unit of work
                var supplier = await _unitOfWork.Companies.GetByIdAsync(request.SupplierId);
                var currencyCode = request.CurrencyCodeId > 0
                           ? await _unitOfWork.Currency.GetByIdAsync(request.CurrencyCodeId)
                           : null;
                var einvoiceTypeCode = request.InvoiceTypeCodeId > 0
                           ? await _unitOfWork.EInvoiceType.GetByIdAsync(request.InvoiceTypeCodeId)
                : null;

                var paymentModeCode = request.PaymentModeId > 0
                          ? await _unitOfWork.PaymentMode.GetByIdAsync((int)request.PaymentModeId)
                : null;
                var taxTypecode = request.TaxTypeId > 0
                            ? await _unitOfWork.TaxType.GetByIdAsync((int)request.TaxTypeId)
                            : null;
                // Map data from the CreateInvoiceCommand (request) into the InvoiceRequestDto
                var invoiceRequestDto = new InvoiceRequestDto
                {
                    // Header information
                    InvoiceNumber = request.InvoiceNumber,
                    IssueDate = request.IssueDate,
                    IssueTime = request.IssueTime,
                    InvoiceTypeCodeListVersionId = einvoiceTypeCode.Code, // adjust if a different property is needed
                                                                          // Assume you have a property for the type code value (if not, assign a default or compute it)
                    InvoiceTypeCodeValue = einvoiceTypeCode.Code,
                    CurrencyCode = currencyCode.Code,
                    BillingPeriodStart = (DateTime)request.BillingPeriodStart,
                    BillingPeriodEnd = (DateTime)request.BillingPeriodEnd,
                    BillReferenceNumber = request.BillReferenceNumber,

                    // Supplier (Seller) Details
                    SupplierTIN = supplier.SupplierTIN,
                    SupplierIdentificationNumber = supplier.SupplierRegistrationNumber, // or use SupplierId.ToString() if appropriate
                    SupplierCityName = supplier.SupplierAddress.CityName,
                    SupplierPostalZone = supplier.SupplierAddress.PostalZone,//Convert.ToInt32(supplier.SupplierAddress.PostalZone),
                    SupplierStateId = supplier.SupplierAddress.State.Code,//Convert.ToInt32(supplier.SupplierAddress.State.Code),
                    SupplierAddress = supplier.SupplierAddress.Address1,
                    SupplierCountryId = supplier.SupplierAddress.Country.Code,
                    SupplierName = supplier.SupplierName,
                    SupplierContactNumber = supplier.SupplierContactNumber,
                    SupplierEmail = supplier.SupplierEmail,
                    SupplierMISCCode = supplier.MSICCode.Code,
                    SupplierMiscName = supplier.MSICCode.Description,


                    // Buyer (Customer) Details
                    BuyerIdentificationNumber = request.Buyer.BuyerIdentificationNumber,
                    BuyerTin = request.Buyer.BuyerTIN,
                    IDType = request.Buyer.BuyerIDType,
                    BuyerCityName = request.Buyer.BuyerCityName,
                    BuyerPostalZone = request.Buyer.BuyerPostalZone,//(int)Convert.ToUInt32(request.Buyer.BuyerPostalZone),
                    BuyerStateId = buyer.Address.State.Code,
                    BuyerAddress1 = request.Buyer.BuyerAddress1,
                    BuyerCountryId = buyer.Address.Country.Code,
                    BuyerName = request.Buyer.BuyerName,
                    BuyerContactNumber = request.Buyer.BuyerContactNumber,
                    BuyerEmail = request.Buyer.BuyerEmail,

                    // Shipping Recipient Details (if provided)
                    ShippingRecipientTIN = request.ShippingRecipientTIN,
                    ShippingRecipientCityName = request.ShippingRecipientCityName,
                    ShippingRecipientPostalZone = request.ShippingRecipientPostalZone,//Convert.ToInt32(request.ShippingRecipientPostalZone),
                    ShippingRecipientStateId = request.ShippingRecipientStateId.ToString(),//request.ShippingRecipientStateId,
                    ShippingRecipientAddress1 = request.ShippingRecipientAddress1,
                    ShippingRecipientCountryId = request.ShippingRecipientCountryId.ToString(),
                    ShippingRecipientName = request.ShippingRecipientName,

                    // Payment & PrePayment Details
                    PaymentModeId = paymentModeCode.Name,// Convert.ToInt32(paymentModeCode.Name),
                    SupplierBankAccount = request.SupplierBankAccount,
                    PaymentTerms = request.PaymentTerms,
                    PrePaymentReference = request.PrePaymentReference,
                    PrePaymentAmount = Convert.ToInt32(request.PrePaymentAmount),
                    PrePaymentDate = (DateTime)request.PrePaymentDate,
                    PrePaymentTime = (TimeSpan)request.PrePaymentTime,

                    // Tax and Monetary Totals
                    TotalTaxAmount = Convert.ToInt32(request.TotalTaxAmount),
                    TotalTaxableAmount = Convert.ToInt32(request.TotalTaxableAmount),
                    TaxTypeId = taxTypecode.Code,//Convert.ToInt32(taxTypecode.Code),
                    //TaxRate = request.TaxRate,
                    TaxExemptionDetails = request.TaxExemptionDetails,
                    TotalExcludingTax = Convert.ToInt32(request.TotalExcludingTax),
                    TotalIncludingTax = Convert.ToInt32(request.TotalIncludingTax),
                    InvoiceAdditionalDiscountAmount = Convert.ToInt32(request.InvoiceAdditionalDiscountAmount),
                    InvoiceAdditionalFeeAmount = Convert.ToInt32(request.InvoiceAdditionalFeeAmount),
                    RoundingAmount = Convert.ToInt32(request.RoundingAmount),
                    TotalPayableAmount = Convert.ToInt32(request.TotalPayableAmount),
                    TotalNetAmount = (double)request.TotalNetAmount,
                    TotalDiscountValue = (double)request.TotalDiscountValue,
                    TotalFeeChargeAmount = (double)request.TotalFeeChargeAmount,
                    TotalTaxAmountPerTaxType = (double)request.TotalTaxAmountPerTaxType,
                    AmountExemptedFromTax = (double)request.AmountExemptedFromTax,
                };


                // Map the Invoice Line Items using asynchronous database lookups for each field.
                var invoiceLineItemsDtos = new List<InvoiceLineItemsDto>();
                var random = new Random();
                foreach (var item in request.InvoiceLineItems)
                {
                    var classificationCode = item.ClassificationCodeId > 0
                         ? await _unitOfWork.ClassificationCode.GetByIdAsync(item.ClassificationCodeId)
                         : null;
                    var taxTypeDb = item.TaxTypeId > 0
                         ? await _unitOfWork.TaxType.GetByIdAsync(item.TaxTypeId)
                         : null;
                    var countryDb = item.CountryId != null
                         ? await _unitOfWork.Countries.GetByIdAsync(item.CountryId.Value)
                         : null;
                    var currencyDb = request.CurrencyCodeId > 0
                         ? await _unitOfWork.Currency.GetByIdAsync(request.CurrencyCodeId)
                    : null;
                    var unitmeasurementDb = item.UnitMeasurementId != null
                         ? await _unitOfWork.UnitMeasurement.GetByIdAsync((int)item.UnitMeasurementId)
                         : null;

                    var lineItemDto = new InvoiceLineItemsDto
                    {
                        // Use the provided line number or assign a random one if zero.
                        LineNumber = random.Next(1, 100000),
                        //LineNumber = item.LineNumber != 0 ? item.LineNumber : random.Next(1, 1000),
                        UnitMeasurement = unitmeasurementDb?.Code ?? item.UnitMeasurementId.ToString(),
                        Quantity = (int)item.Quantity,
                        CurrencyCode = currencyDb?.Code ?? "N/A",
                        Subtotal = Convert.ToDouble(item.Subtotal),
                        DiscountAmount = Convert.ToDouble(item.DiscountAmount),
                        DiscountRate = Convert.ToDouble(item.DiscountRate),
                        TaxAmount = Convert.ToDouble(item.TaxAmount),
                        TotalExcludingTax = Convert.ToDouble(item.TotalExcludingTax),
                        // For TaxTypeId, CountryId, and ClassificationCodeId, use the fetched values if available.
                        TaxTypeId = taxTypeDb.Code,
                        TaxRate = Convert.ToDouble(item.TaxRate),
                        TaxExemptionDetails = item.TaxExemptionDetails,
                        Description = item.Description,
                        CountryId = countryDb.Code,
                        ClassificationCodeId = classificationCode.Code,
                        UnitPrice = Convert.ToDouble(item.UnitPrice)
                    };

                    invoiceLineItemsDtos.Add(lineItemDto);
                }

                invoiceRequestDto.InvoiceLineItems = invoiceLineItemsDtos;

                // Now, create an instance of the InvoiceMapper and map the DTO into the InvoiceXmlDto.
                var mapper = new InvoiceMapper();
                InvoiceXmlDto invoiceXmlDto = mapper.MapToInvoiceXmlDto(invoiceRequestDto);

                // Call DocumentProcessor to process the document into Base64 and hash
                List<DocumentSubmissionRequest> documentRequest = DocumentProcessor.ProcessDocument(invoiceXmlDto, "XML", existingInvoice.InvoiceNumber);

                var clientId = supplier.ClientId;
                var clientSecret = supplier.SecretId;


                // Step 2: Get access token using the retrieved clientId and clientSecret
                var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);


                // Call the SubmitDocumentsAsync method
                var submitResponse = await _lhdnService.SubmitDocumentsAsync(accessTokenResponse.AccessToken, documentRequest);

                /// Here you check if the submission response indicates any rejections.
                var submissionUid = submitResponse.SubmissionUID;
                var getInvoice = await _unitOfWork.Invoices.GetInvoiceByInvoiceNumberAsync(request.InvoiceNumber);
                //Accepted documents
                if (submitResponse.AcceptedDocuments != null && submitResponse.AcceptedDocuments.Any())
                {
                    foreach (var accepted in submitResponse.AcceptedDocuments)
                    {
                        var documentSubmission = new DocumentSubmission
                        (
                            submissionUid,
                            getInvoice.Id,// invoiceId
                            submitResponse.AcceptedDocuments.Count //documentCount
                            //, "Test" //createdByUserId
                            //, null //errorMessage
                            );
                        await _unitOfWork.DocumentSubmission.AddAsync(documentSubmission);
                    }
                }
                // Handle reject documents
                if (submitResponse.RejectedDocuments != null && submitResponse.RejectedDocuments.Any())
                {
                    foreach (var rejected in submitResponse.RejectedDocuments)
                    {
                        var reason = rejected.Error?.Message.ToLower();
                        if (reason != null)
                        {
                            if (reason.Contains("tin"))
                            {

                            }
                            else if (reason.Contains("Classification"))
                            {

                            }
                        }
                        var rejectDocuments = new RejectedDocument(
                             (int)Convert.ToInt32(submissionUid) //documentSubmissionID
                            , (int)Convert.ToInt32(submissionUid) //submissionId
                            , null // errorId
                            , DateTime.UtcNow, //dateTimeRecieved
                            DateTime.UtcNow //dateTimeRejected
                            );
                        await _unitOfWork.RejectedDocument.AddAsync(rejectDocuments);
                    }
                }
                //await _context.savechagesAsync();
                // Even if there are rejections, the invoice is created.
                bool submissionSuccessful = submitResponse != null
                && (submitResponse.RejectedDocuments == null || !submitResponse.RejectedDocuments.Any());

                var resultDto = new InvoiceSubmissionResultDto
                {
                    InvoiceId = existingInvoice.Id,
                    SubmissionSuccessful = submissionSuccessful,
                    SubmissionResponse = submitResponse
                };

                if (submissionSuccessful)
                {
                    return Result.Success(resultDto, "Invoice was already created now documents submitted successfully.");
                }
                else
                {
                    // You can log the errors and return a success for invoice creation but with a warning message.
                    return Result.Success(resultDto, "Invoice was already created, but again document submission encountered errors.");
                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }
}
