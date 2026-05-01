using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Application.Features.Invoice.Queries.Get;
using Application.Features.Invoice.Queries.GetDocumentTypes;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetDocumentTypeById;

internal sealed class GetDocumentTypeByIdHandler : IQueryHandler<GetDocumentTypeByIdQuery, DocumentTypeResponseById>
{
    private readonly ILhdnService _lhdnService;
    private readonly IUnitOfWork _unitOfWork;
    public GetDocumentTypeByIdHandler(ILhdnService lhdnService, IUnitOfWork unitOfWork)
    {
        _lhdnService = lhdnService;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<DocumentTypeResponseById>> Handle(GetDocumentTypeByIdQuery request, CancellationToken cancellationToken)
    {
        // Step 1: Get the clientId, clientSecret, and supplierId from the UnitOfWork
        var companySettings = await _unitOfWork.Companies.GetByIdAsync(request.SupplierId);
        if (companySettings == null)
        {
            return Result.Failure<DocumentTypeResponseById>(new Error("Settings.NotFound", "Company settings not found."));
        }

        var clientId = companySettings.ClientId;
        var clientSecret = companySettings.SecretId;

        // Step 2: Get access token using the retrieved clientId and clientSecret
        var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);

        if (accessTokenResponse == null || string.IsNullOrEmpty(accessTokenResponse.AccessToken))
        {
            return Result.Failure<DocumentTypeResponseById>(new Error("Authentication.Failed", "Failed to get access token."));
        }

        // Step 3: Validate the TIN using the access token and the request details
        var validationResponse = await _lhdnService.GetDocumentTypeAsync(accessTokenResponse.AccessToken, request.DocumentTypeId);

        if (validationResponse == null)
        {
            return Result.Failure<DocumentTypeResponseById>(new Error("DocumentType.Failed", "Failed to Get Document type."));
        }
        else
        {
            return Result.Success(validationResponse, "Document type is valid.");
        }

        //if (validationResponse.IsValid)
        //{
        //    return Result.Success(validationResponse, "TIN is valid.");
        //}
        //else
        //{
        //    return Result.Failure<DocumentTypesResponse>(new Error("Validation.InvalidTIN", validationResponse.Message));
        //}
    }
}
