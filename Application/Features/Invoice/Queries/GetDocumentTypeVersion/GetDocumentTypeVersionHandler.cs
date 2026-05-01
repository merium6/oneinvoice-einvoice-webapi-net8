using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Application.Features.Invoice.Queries.Get;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetDocumentTypeVersion;

internal sealed class GetDocumentTypeVersionHandler : IQueryHandler<GetDocumentTypeVersionQuery, DocumentTypeVersionResponse>
{
    private readonly ILhdnService _lhdnService;
    private readonly IUnitOfWork _unitOfWork;

    public GetDocumentTypeVersionHandler(ILhdnService lhdnService, IUnitOfWork unitOfWork)
    {
        _lhdnService = lhdnService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DocumentTypeVersionResponse>> Handle(GetDocumentTypeVersionQuery request, CancellationToken cancellationToken)
    {
        // Step 1: Get the clientId, clientSecret, and supplierId from the UnitOfWork
        var companySettings = await _unitOfWork.Companies.GetByIdAsync(request.SupplierId);
        if (companySettings == null)
        {
            return Result.Failure<DocumentTypeVersionResponse>(new Error("Settings.NotFound", "Company settings not found."));
        }

        var clientId = companySettings.ClientId;
        var clientSecret = companySettings.SecretId;

        // Step 2: Get access token using the retrieved clientId and clientSecret
        var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);

        if (accessTokenResponse == null || string.IsNullOrEmpty(accessTokenResponse.AccessToken))
        {
            return Result.Failure<DocumentTypeVersionResponse>(new Error("Authentication.Failed", "Failed to get access token."));
        }

        // Step 3: Validate the TIN using the access token and the request details
        var documentTypeVersion = await _lhdnService.GetDocumentTypeVersionAsync(accessTokenResponse.AccessToken, request.DocumentTypeId, request.VersionId);

        if (documentTypeVersion == null)
        {
            return Result.Failure<DocumentTypeVersionResponse>(new Error("DocumentTypeVersion.Failed", "Failed to get document type version."));
        }
        else
        {
            return Result.Success(documentTypeVersion, "Document type version.");
        }
        //if (validationResponse.IsValid)
        //{
        //    return Result.Success(validationResponse, "TIN is valid.");
        //}
        //else
        //{
        //    return Result.Failure<TaxpayerValidationResponse>(new Error("Validation.InvalidTIN", validationResponse.Message));
        //}
    }
}
