using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetDocumentTypes;

internal sealed class GetDocumentTypeHandler : IQueryHandler<GetDocumentTypesQuery, Result<DocumentTypesResponse>>
{
    private readonly ILhdnService _lhdnService;
    public GetDocumentTypeHandler(ILhdnService lhdnService)
    {
        _lhdnService = lhdnService;
    }
    public async Task<Result<Result<DocumentTypesResponse>>> Handle(GetDocumentTypesQuery request, CancellationToken cancellationToken)
    {
        var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(request.ClientId ,request.ClientSecret);
        if (accessTokenResponse == null || string.IsNullOrEmpty(accessTokenResponse.AccessToken))
        {
            return Result.Failure<Result<DocumentTypesResponse>>(new Domain.Shared.Error("Authentication.Failed", "Failed to get access token."));
        }
        var documentTypes = await _lhdnService.GetDocumentTypesAsync(accessTokenResponse.AccessToken);
        if (documentTypes == null)
        {
            return Result.Failure<Result<DocumentTypesResponse>>(new Domain.Shared.Error("DocumentTypes.NotFound", "No documents types found."));
        }
        return Result.Success(documentTypes, "Document types retrieved successfully.");
    }
}
