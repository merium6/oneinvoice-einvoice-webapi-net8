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

namespace Application.Features.Invoice.Queries.GetRecentDocuments;

internal sealed class GetRecentDocumentsHandler : IQueryHandler<GetRecentDocumentsQuery, GetRecentDocumentsResponse>
{
    private readonly ILhdnService _lhdnService;
    private readonly IUnitOfWork _unitOfWork;

    public GetRecentDocumentsHandler(ILhdnService lhdnService, IUnitOfWork unitOfWork)
    {
        _lhdnService = lhdnService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetRecentDocumentsResponse>> Handle(GetRecentDocumentsQuery request, CancellationToken cancellationToken)
    {
        // Step 1: Get the clientId, clientSecret, and supplierId from the UnitOfWork
        var companySettings = await _unitOfWork.Companies.GetByIdAsync(request.SupplierId);
        if (companySettings == null)
        {
            return Result.Failure<GetRecentDocumentsResponse>(new Error("Settings.NotFound", "Company settings not found."));
        }

        var clientId = companySettings.ClientId;
        var clientSecret = companySettings.SecretId;

        // Step 2: Get access token using the retrieved clientId and clientSecret
        var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);

        if (accessTokenResponse == null || string.IsNullOrEmpty(accessTokenResponse.AccessToken))
        {
            return Result.Failure<GetRecentDocumentsResponse>(new Error("Authentication.Failed", "Failed to get access token."));
        }

        // Step 3: Validate the TIN using the access token and the request details
        var recentDocuments = await _lhdnService.GetRecentDocumentsAsync(accessTokenResponse.AccessToken, request.Request);

        if (recentDocuments == null)
        {
            return Result.Failure<GetRecentDocumentsResponse>(new Error("GetRecentDocument.Failed", "Failed to get recent documents."));
        }
        else
        {
            return Result.Success(recentDocuments, "Recent documents.");
        }
        //if (recentDocuments.IsValid)
        //{
        //    return Result.Success(recentDocuments, "Recent documents.");
        //}
        //else
        //{
        //    return Result.Failure<GetRecentDocumentsResponse>(new Error("Validation.InvalidTIN", recentDocuments.Message));
        //}
    }
}
