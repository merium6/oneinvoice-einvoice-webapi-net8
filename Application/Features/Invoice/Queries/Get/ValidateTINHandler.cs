using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.Get;


internal sealed class ValidateTINHandler : IQueryHandler<ValidateTINQuery, TaxpayerValidationResponse>
{
    private readonly ILhdnService _lhdnService;
    private readonly IUnitOfWork _unitOfWork;

    public ValidateTINHandler(ILhdnService lhdnService, IUnitOfWork unitOfWork)
    {
        _lhdnService = lhdnService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TaxpayerValidationResponse>> Handle(ValidateTINQuery request, CancellationToken cancellationToken)
    {
        // Step 1: Get the clientId, clientSecret, and supplierId from the UnitOfWork
        var companySettings = await _unitOfWork.Companies.GetByIdAsync(request.SupplierId);
        if (companySettings == null)
        {
            return Result.Failure<TaxpayerValidationResponse>(new Error("Company.NotFound", "Company not found."));
        }

        var clientId = companySettings.ClientId;
        var clientSecret = companySettings.SecretId;

        // Step 2: Get access token using the retrieved clientId and clientSecret
        var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);

        if (accessTokenResponse == null || string.IsNullOrEmpty(accessTokenResponse.AccessToken))
        {
            return Result.Failure<TaxpayerValidationResponse>(new Error("Authentication.Failed", "Failed to get access token."));
        }

        // Step 3: Validate the TIN using the access token and the request details
        var validationResponse = await _lhdnService.ValidateTaxpayerTinAsync(accessTokenResponse.AccessToken, request.Tin, request.IdType, request.IdValue);

        if (validationResponse == null)
        {
            return Result.Failure<TaxpayerValidationResponse>(new Error("Validation.Failed", "Failed to validate TIN."));
        }

        if (validationResponse.IsValid)
        {
            return Result.Success(validationResponse, "TIN is valid.");
        }
        else
        {
            return Result.Failure<TaxpayerValidationResponse>(new Error("Validation.InvalidTIN", validationResponse.Message));
        }
    }
}
