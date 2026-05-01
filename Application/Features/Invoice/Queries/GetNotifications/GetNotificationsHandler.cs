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

namespace Application.Features.Invoice.Queries.GetNotifications;

internal sealed class GetNotificationsHandler : IQueryHandler<GetNotificationsQuery, NotificationResponse>
{
    private readonly ILhdnService _lhdnService;
    private readonly IUnitOfWork _unitOfWork;

    public GetNotificationsHandler(ILhdnService lhdnService, IUnitOfWork unitOfWork)
    {
        _lhdnService = lhdnService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<NotificationResponse>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        // Step 1: Get the clientId, clientSecret, and supplierId from the UnitOfWork
        var companySettings = await _unitOfWork.Companies.GetByIdAsync(request.supplierId);
        if (companySettings == null)
        {
            return Result.Failure<NotificationResponse>(new Error("Settings.NotFound", "Company settings not found."));
        }

        var clientId = companySettings.ClientId;
        var clientSecret = companySettings.SecretId;

        // Step 2: Get access token using the retrieved clientId and clientSecret
        var accessTokenResponse = await _lhdnService.GetAccessTokenAsync(clientId, clientSecret);

        if (accessTokenResponse == null || string.IsNullOrEmpty(accessTokenResponse.AccessToken))
        {
            return Result.Failure<NotificationResponse>(new Error("Authentication.Failed", "Failed to get access token."));
        }

        // Step 3: Validate the TIN using the access token and the request details
        var notificationResponse = await _lhdnService.GetNotificationsAsync(accessTokenResponse.AccessToken, request.NotificationQueryParameters);

        if (notificationResponse == null)
        {
            return Result.Failure<NotificationResponse>(new Error("Notification.Failed", "Failed to get notifications."));
        }
        else
        {
            return Result.Success(notificationResponse, "Notification response.");
        }
        //if (notificationResponse.IsValid)
        //{
        //    return Result.Success(validationResponse, "TIN is valid.");
        //}
        //else
        //{
        //    return Result.Failure<NotificationResponse>(new Error("Validation.InvalidTIN", validationResponse.Message));
        //}
    }
}
