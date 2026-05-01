using Application.Abstractions.ThirdParty.LhdnService;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.ThirdParty.LhdnService;
public class LhdnService : ILhdnService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly ILogger<LhdnService> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private const string TokenEndpoint = "connect/token"; // Define token endpoint
    private const string DocumentTypesEndpoint = "api/v1.0/documenttypes";
    private const string NotificationsEndpoint = "api/v1.0/notifications/taxpayer";
    private const string ValidateTinEndpoint = "api/v1.0/taxpayer/validate";
    private const string SubmitDocumentsEndpoint = "api/v1.0/documentsubmissions/";
    private const string CancelDocumentEndpoint = "api/v1.0/documents/state";
    private const string RejectDocumentEndpoint = "api/v1.0/documents/state";
    private const string GetRecentDocumentsEndpoint = "api/v1.0/documents/recent";
    private const string GetSubmissionEndpoint = "api/v1.0/documentsubmissions";
    private const string GetDocumentEndpoint = "api/v1.0/documents/{0}/raw";
    private const string GetDocumentDetailsEndpoint = "api/v1.0/documents/{0}/details";
    private const string SearchDocumentsEndpoint = "api/v1.0/documents/search";
    private const string SearchTaxpayerTinEndpoint = "api/v1.0/taxpayer/search/tin";

    public LhdnService(HttpClient httpClient, IOptions<LhdnSettings> settings, ILogger<LhdnService> logger, IUnitOfWork unitOfWork)
    {
        _httpClient = httpClient;
        _baseUrl = settings.Value.BaseUrl; // Get BaseUrl from configuration
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    public async Task<LhdnTokenResponse?> GetAccessTokenAsync(string clientId, string clientSecret)
    {
        var tokenUrl = $"{_baseUrl}{TokenEndpoint}";

        var requestBody = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", clientId),
            new KeyValuePair<string, string>("client_secret", clientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("scope", "InvoicingAPI")
        });
        
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, tokenUrl)
        {
            Content = requestBody
        };
        requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
               
                var CurrentTime = DateTime.UtcNow;
               // string message = $"Failed to get access token. Status Code: {response.StatusCode}, Response: {responseContent}";
               // await AddInvoiceLog(null, null, "GetAccessTokenAsync", CurrentTime, message,null,null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Failed to get access token. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, responseContent);
                return null;
            }
           
            var tokenResponse = JsonSerializer.Deserialize<LhdnTokenResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
           // await AddInvoiceLog(null, null, "GetAccessTokenAsync", DateTime.UtcNow, "Get access Token Successfully",null, null, LogLevelEnum.Success.ToString(),null);
            return tokenResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while requesting an access token.");
           // await AddInvoiceLog(null, null, "GetAccessTokenAsync", DateTime.UtcNow, ex.Message,ex.InnerException?.Message,ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            return null;
        }
    }

    /// <summary>
    /// Retrieves all document types.
    /// </summary>
    public async Task<DocumentTypesResponse?> GetDocumentTypesAsync(string accessToken)
    {
        var requestUrl = $"{_baseUrl}/{DocumentTypesEndpoint}";
        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
               // var message = $"Failed to fetch document types. Status Code: {response.StatusCode}, Response: {json}";
               // await AddInvoiceLog(null, null,"GetDocumentTypesAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Failed to fetch document types. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
                return null;
            }
            
           // await AddInvoiceLog(null, null,"GetDocumentTypesAsync", DateTime.UtcNow, "Get doucument types Successfully", null, null, LogLevelEnum.Success.ToString(),null); 
            return JsonSerializer.Deserialize<DocumentTypesResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, null,"GetDocumentTypesAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching document types.");

            return null;
        }
    }

    /// <summary>
    /// Retrieves a specific document type by ID.
    /// </summary>
    public async Task<DocumentTypeResponseById?> GetDocumentTypeAsync(string accessToken, int documentTypeId)
    {
        var requestUrl = $"{_baseUrl}/{DocumentTypesEndpoint}/{documentTypeId}";
        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
               // var message = $"Failed to fetch document types. Status Code: {response.StatusCode}, Response: {json}";
               // await AddInvoiceLog(null, null, "GetDocumentTypesAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Failed to fetch document type. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
                return null;
            }
           // await AddInvoiceLog(null, null, "GetDocumentTypesAsync", DateTime.UtcNow, "Get doucument types Successfully", null, null, LogLevelEnum.Success.ToString(),null);
            return JsonSerializer.Deserialize<DocumentTypeResponseById>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
          //  await AddInvoiceLog(null, null, "GetDocumentTypesAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching document type.");
            return null;
        }
    }
    public async Task<DocumentTypeVersionResponse?> GetDocumentTypeVersionAsync(string accessToken, int documentTypeId, int versionId)
    {
        var requestUrl = $"{_baseUrl}/{DocumentTypesEndpoint}/{documentTypeId}/versions/{versionId}";
        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                //var message = $"Failed to fetch document type version. Status Code: {response.StatusCode}, Response: {json}";
               // await AddInvoiceLog(null, null, "GetDocumentTypeVersionAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Failed to fetch document type version. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
                return null;
            }
          //  await AddInvoiceLog(null, null, "GetDocumentTypeVersionAsync", DateTime.UtcNow, "Get doucument type version Successfully", null, null, LogLevelEnum.Success.ToString(),null);
            return JsonSerializer.Deserialize<DocumentTypeVersionResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, null, "GetDocumentTypeVersionAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching document type version.");
            return null;
        }
    }
    public async Task<NotificationResponse?> GetNotificationsAsync(string accessToken, NotificationQueryParameters queryParameters)
    {
        var requestUrl = $"{_baseUrl}/{NotificationsEndpoint}";

        var queryParams = new List<string>();

        if (queryParameters.DateFrom.HasValue)
            queryParams.Add($"dateFrom={queryParameters.DateFrom.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (queryParameters.DateTo.HasValue)
            queryParams.Add($"dateTo={queryParameters.DateTo.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (!string.IsNullOrEmpty(queryParameters.Type))
            queryParams.Add($"type={queryParameters.Type}");

        if (!string.IsNullOrEmpty(queryParameters.Language))
            queryParams.Add($"language={queryParameters.Language}");

        if (!string.IsNullOrEmpty(queryParameters.Status))
            queryParams.Add($"status={queryParameters.Status}");

        if (queryParameters.PageNo.HasValue)
            queryParams.Add($"pageNo={queryParameters.PageNo.Value}");

        if (queryParameters.PageSize.HasValue)
            queryParams.Add($"pageSize={queryParameters.PageSize.Value}");

        if (queryParams.Count > 0)
            requestUrl += "?" + string.Join("&", queryParams);

        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
               // var message = $"Failed to fetch notification. Status Code: {response.StatusCode}, Response: {json}";
               // await AddInvoiceLog(null, null, "GetNotificationsAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Failed to fetch notifications. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
                return null;
            }
           // await AddInvoiceLog(null, null, "GetNotificationsAsync", DateTime.UtcNow, "Get notification Successfully", null, null, LogLevelEnum.Success.ToString(),null);
            return JsonSerializer.Deserialize<NotificationResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, null, "GetNotificationsAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching notifications.");
            return null;
        }
    }
    public async Task<TaxpayerValidationResponse?> ValidateTaxpayerTinAsync(string accessToken, string tin, string idType, string idValue)
    {
        var requestUrl = $"{_baseUrl}/{ValidateTinEndpoint}/{tin}?idType={idType}&idValue={idValue}";

        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
              //  await AddInvoiceLog(null, null, "ValidateTaxpayerTinAsync", DateTime.UtcNow, "Tin is valid", null, null, LogLevelEnum.Success.ToString(),null);
                return new TaxpayerValidationResponse
                {
                    IsValid = true,
                    Message = "TIN is valid."
                };
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
               // var Message = $"Failed to fetch document types. Status Code: {response.StatusCode}, Response: {json}";
               // await AddInvoiceLog(null, null, "ValidateTaxpayerTinAsync", DateTime.UtcNow, Message, null, null, LogLevelEnum.Error.ToString(),null);
                return new TaxpayerValidationResponse
                {
                    IsValid = false,
                    Message = "TIN and ID combination not found or invalid."
                };
            }
           // var message = $"Failed to validate Tin. Status Code: {response.StatusCode}, Response: {json}";
           // await AddInvoiceLog(null, null, "ValidateTaxpayerTinAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to validate TIN. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return new TaxpayerValidationResponse
            {
                IsValid = false,
                Message = "Invalid TIN or input parameters."
            };
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, null, "GetDocumentTypesAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            //_logger.LogError(ex, "An error occurred while validating TIN.");
            return new TaxpayerValidationResponse
            {
                IsValid = false,
                Message = "An error occurred while processing the request."
            };
        }
    }
    public async Task<DocumentSubmissionResponse?> SubmitDocumentsAsync(string accessToken, List<DocumentSubmissionRequest> documents)
    {
        var requestUrl = $"{_baseUrl}/{SubmitDocumentsEndpoint}";

        var requestBody = new { documents };
        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = jsonContent;

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, null, "SubmitDocumentsAsync", DateTime.UtcNow, "Submit doucuments  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<DocumentSubmissionResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            else
            {
                return JsonSerializer.Deserialize<DocumentSubmissionResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            }

            _logger.LogError("Failed to submit documents. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return null;
        }
        catch (Exception ex)
        {
            //await AddInvoiceLog(null, null, "SubmitDocumentsAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while submitting documents.");
            return null;
        }
    }
    public async Task<CancelDocumentResponse?> CancelDocumentAsync(string accessToken, string documentUuid, string reason)
    {
        var requestUrl = $"{_baseUrl}/{CancelDocumentEndpoint}/{documentUuid}/state";

        var requestBody = new CancelDocumentRequest
        {
            Status = "cancelled",
            Reason = reason
        };

        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Put, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = jsonContent;

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, documentUuid, "CancelDocumentAsync", DateTime.UtcNow, "canncel doucument  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<CancelDocumentResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
          //  var message = $"Failed to cancel document. Status Code: {response.StatusCode}, Response: {json}";
          //  await AddInvoiceLog(null, documentUuid, "CancelDocumentAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to cancel document. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return new CancelDocumentResponse
            {
                Uuid = documentUuid,
                Status = "Failed",
                Error = json
            };
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, documentUuid, "CancelDocumentAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while canceling the document.");
            return new CancelDocumentResponse
            {
                Uuid = documentUuid,
                Status = "Failed",
                Error = "An unexpected error occurred."
            };
        }
    }
    public async Task<RejectDocumentResponse?> RejectDocumentAsync(string accessToken, string documentUuid, string reason)
    {
        var requestUrl = $"{_baseUrl}/{RejectDocumentEndpoint}/{documentUuid}/state";

        var requestBody = new RejectDocumentRequest
        {
            Status = "rejected",
            Reason = reason
        };

        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Put, requestUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = jsonContent;

        try
        {
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, documentUuid, "RejectDocumentAsync", DateTime.UtcNow, "Reject doucument  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<RejectDocumentResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

           // var message = $"Failed to reject document . Status Code: {response.StatusCode}, Response: {json}";
          //  await AddInvoiceLog(null, documentUuid, "RejectDocumentAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to reject document. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return new RejectDocumentResponse
            {
                Uuid = documentUuid,
                Status = "Failed",
                Error = json
            };
        }
        catch (Exception ex)
        {
          //  await AddInvoiceLog(null, documentUuid, "RejectDocumentAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while rejecting the document.");
            return new RejectDocumentResponse
            {
                Uuid = documentUuid,
                Status = "Failed",
                Error = "An unexpected error occurred."
            };
        }
    }

    public async Task<GetRecentDocumentsResponse?> GetRecentDocumentsAsync(string accessToken, GetRecentDocumentsRequest request)
    {
        var requestUrl = $"{_baseUrl}/{GetRecentDocumentsEndpoint}?" +
                         $"pageNo={request.PageNo}&pageSize={request.PageSize}" +
                         $"&submissionDateFrom={Uri.EscapeDataString(request.SubmissionDateFrom?.ToString("O") ?? string.Empty)}" +
                         $"&submissionDateTo={Uri.EscapeDataString(request.SubmissionDateTo?.ToString("O") ?? string.Empty)}" +
                         $"&issueDateFrom={Uri.EscapeDataString(request.IssueDateFrom?.ToString("O") ?? string.Empty)}" +
                         $"&issueDateTo={Uri.EscapeDataString(request.IssueDateTo?.ToString("O") ?? string.Empty)}" +
                         $"&InvoiceDirection={Uri.EscapeDataString(request.InvoiceDirection ?? string.Empty)}" +
                         $"&status={Uri.EscapeDataString(request.Status ?? string.Empty)}" +
                         $"&documentType={Uri.EscapeDataString(request.DocumentType ?? string.Empty)}" +
                         $"&receiverIdType={Uri.EscapeDataString(request.ReceiverIdType ?? string.Empty)}" +
                         $"&receiverId={Uri.EscapeDataString(request.ReceiverId ?? string.Empty)}" +
                         $"&issuerIdType={Uri.EscapeDataString(request.IssuerIdType ?? string.Empty)}" +
                         $"&issuerId={Uri.EscapeDataString(request.IssuerId ?? string.Empty)}" +
                         $"&receiverTin={Uri.EscapeDataString(request.ReceiverTin ?? string.Empty)}" +
                         $"&issuerTin={Uri.EscapeDataString(request.IssuerTin ?? string.Empty)}";

        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
              //  await AddInvoiceLog(null, null, "GetRecentDocumentsAsync", DateTime.UtcNow, "Get Recent doucument  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<GetRecentDocumentsResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
           // var message = $"Failed to fetch recent document . Status Code: {response.StatusCode}, Response: {json}";
           // await AddInvoiceLog(null, null, "GetRecentDocumentsAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to fetch recent documents. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return null;
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, null, "GetRecentDocumentsAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching recent documents.");
            return null;
        }
    }

    public async Task<GetSubmissionResponse?> GetSubmissionAsync(string accessToken, string submissionUid, int? pageNo = null, int? pageSize = null)
    {
        var requestUrl = $"{_baseUrl}/{GetSubmissionEndpoint}/{submissionUid}";

        var queryParams = new List<string>();

        if (pageNo.HasValue)
            queryParams.Add($"pageNo={pageNo.Value}");
        if (pageSize.HasValue)
            queryParams.Add($"pageSize={pageSize.Value}");

        if (queryParams.Count > 0)
            requestUrl += "?" + string.Join("&", queryParams);

        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, null, "GetSubmissionAsync", DateTime.UtcNow, "Get Submission details Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<GetSubmissionResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
           // var message = $"Failed to fetch submission details . Status Code: {response.StatusCode}, Response: {json}";
          //  await AddInvoiceLog(null, null, "GetSubmissionAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to fetch submission details. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return null;
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, null, "GetSubmissionAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching submission details.");
            return null;
        }
    }
    public async Task<GetDocumentResponse?> GetDocumentAsync(string accessToken, string documentUuid, string format)
    {
        var requestUrl = $"{_baseUrl}/{string.Format(GetDocumentEndpoint, documentUuid)}";

        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(format.ToLower() == "xml" ? "application/xml" : "application/json"));

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                //await AddInvoiceLog(null, documentUuid, "GetDocumentAsync", DateTime.UtcNow, "Get doucument  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<GetDocumentResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
           // var message = $"Failed to fetch document . Status Code: {response.StatusCode}, Response: {content}";
           // await AddInvoiceLog(null, documentUuid, "GetDocumentAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);

            _logger.LogError("Failed to fetch document. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, content);
            return null;
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, documentUuid, "GetDocumentAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching the document.");
            return null;
        }
    }

    public async Task<DocumentDetailsResponse?> GetDocumentDetailsAsync(string accessToken, string documentUuid)
    {
        var requestUrl = $"{_baseUrl}/{string.Format(GetDocumentDetailsEndpoint, documentUuid)}";

        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, documentUuid, "GetDocumentDetailsAsync", DateTime.UtcNow, "Fetch doucument  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                //return JsonSerializer.Deserialize<DocumentDetailsResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                return JsonSerializer.Deserialize<DocumentDetailsResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

          //  var message = $"Failed to fetch document . Status Code: {response.StatusCode}, Response: {json}";
          //  await AddInvoiceLog(null, documentUuid, "GetDocumentDetailsAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to fetch document details. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return null;
        }
        catch (Exception ex)
        {
            //await AddInvoiceLog(null, documentUuid, "GetDocumentDetailsAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(), ex.ToString());
            _logger.LogError(ex, "An error occurred while fetching document details.");
            return null;
        }
    }

    public async Task<SearchDocumentsResponse?> SearchDocumentsAsync(
    string accessToken,
    SearchDocumentsRequest request)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(request.Uuid))
            queryParams.Add($"uuid={request.Uuid}");

        if (request.SubmissionDateFrom.HasValue)
            queryParams.Add($"submissionDateFrom={request.SubmissionDateFrom.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (request.SubmissionDateTo.HasValue)
            queryParams.Add($"submissionDateTo={request.SubmissionDateTo.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (request.IssueDateFrom.HasValue)
            queryParams.Add($"issueDateFrom={request.IssueDateFrom.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (request.IssueDateTo.HasValue)
            queryParams.Add($"issueDateTo={request.IssueDateTo.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (request.PageSize.HasValue)
            queryParams.Add($"pageSize={request.PageSize.Value}");

        if (request.PageNo.HasValue)
            queryParams.Add($"pageNo={request.PageNo.Value}");

        if (!string.IsNullOrEmpty(request.InvoiceDirection))
            queryParams.Add($"invoiceDirection={request.InvoiceDirection}");

        if (!string.IsNullOrEmpty(request.Status))
            queryParams.Add($"status={request.Status}");

        if (!string.IsNullOrEmpty(request.DocumentType))
            queryParams.Add($"documentType={request.DocumentType}");

        if (!string.IsNullOrEmpty(request.SearchQuery))
            queryParams.Add($"searchQuery={request.SearchQuery}");

        var requestUrl = $"{_baseUrl}/{SearchDocumentsEndpoint}";

        if (queryParams.Count > 0)
            requestUrl += "?" + string.Join("&", queryParams);

        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, request.Uuid, "SearchDocumentsAsync", DateTime.UtcNow, "Search doucument  Successfully", null, null, LogLevelEnum.Success.ToString(),null);
                return JsonSerializer.Deserialize<SearchDocumentsResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
           // var message = $"Failed to search document . Status Code: {response.StatusCode}, Response: {json}";
           // await AddInvoiceLog(null, request.Uuid, "SearchDocumentsAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
            _logger.LogError("Failed to search documents. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            return null;
        }
        catch (Exception ex)
        {
           // await AddInvoiceLog(null, request.Uuid, "SearchDocumentsAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(),ex.ToString()); 
            _logger.LogError(ex, "An error occurred while searching for documents.");
            return null;
        }
    }

    public async Task<SearchTaxpayerTinResponse?> SearchTaxpayerTinAsync(
      string accessToken,
      SearchTaxpayerTinRequest request)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(request.TaxpayerName))
            queryParams.Add($"taxpayerName={Uri.EscapeDataString(request.TaxpayerName)}");

        if (!string.IsNullOrEmpty(request.IdType))
            queryParams.Add($"idType={Uri.EscapeDataString(request.IdType)}");

        if (!string.IsNullOrEmpty(request.IdValue))
            queryParams.Add($"idValue={Uri.EscapeDataString(request.IdValue)}");

        if (queryParams.Count == 0)
        {
            _logger.LogError("Invalid search criteria: Either TaxpayerName or both IdType and IdValue must be provided.");
            return null;
        }

        var requestUrl = $"{_baseUrl}/{SearchTaxpayerTinEndpoint}?" + string.Join("&", queryParams);
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(requestMessage);
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
               // await AddInvoiceLog(null, null, "SearchTaxpayerTinAsync", DateTime.UtcNow, "Get  TIN  Successfully", null, null, LogLevelEnum.Success.ToString(), null);
                return JsonSerializer.Deserialize<SearchTaxpayerTinResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
               // var message = $"No TIN found for the given search parameters. Status Code: {response.StatusCode}, Response: {json}";
               // await AddInvoiceLog(null, null, "SearchTaxpayerTinAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogWarning("No TIN found for the given search parameters.");
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                //var message = $"Bad request:More then one TIN found,Refine the search. Status Code: {response.StatusCode}, Response: {json}";
                //await AddInvoiceLog(null, null, "SearchTaxpayerTinAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Bad request: More than one TIN found, refine the search.");
            }
            else
            {
                //var message = $"Failed to search TIN. Status Code: {response.StatusCode}, Response: {json}";
              //  await AddInvoiceLog(null, null, "SearchTaxpayerTinAsync", DateTime.UtcNow, message, null, null, LogLevelEnum.Error.ToString(),null);
                _logger.LogError("Failed to search TIN. Status Code: {StatusCode}, Response: {ResponseContent}", response.StatusCode, json);
            }
            return null;
        }
        catch (Exception ex)
        {
          //  await AddInvoiceLog(null, null, "SearchTaxpayerTinAsync", DateTime.UtcNow, ex.Message, ex.InnerException?.Message, ex.StackTrace, LogLevelEnum.Exception.ToString(),ex.ToString());
            _logger.LogError(ex, "An error occurred while searching for TIN.");
            return null;
        }
    }
    //private async Task  AddInvoiceLog(int? InvoiceId,string? Uuid ,string MethodName,DateTime CurrentTime,string Message,string? InnerException,string? StackTrace,string LogLevel,string? ExceptionDetail)
    //{
    //    try
    //    {
    //        var InvoiceLogData = new Domain.Entities.InvoiceLog(InvoiceId,
    //                  Uuid,
    //                  MethodName,
    //                  CurrentTime,
    //                  Message,
    //                  InnerException,
    //                  StackTrace,
    //                  LogLevel,
    //                 ExceptionDetail
    //                   );
    //        await _unitOfWork.InvoiceLog.AddAsync(InvoiceLogData);
    //        await _unitOfWork.SaveChangesAsync();
    //    }catch(Exception ex)
    //    {
    //        throw;
    //    }
    //}
}

