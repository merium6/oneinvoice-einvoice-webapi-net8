using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public interface ILhdnService
{
    Task<LhdnTokenResponse?> GetAccessTokenAsync(string clientId,string clientSecret);
    Task<DocumentTypesResponse?> GetDocumentTypesAsync(string accessToken);
    Task<DocumentTypeResponseById?> GetDocumentTypeAsync(string accessToken, int documentTypeId);
    Task<DocumentTypeVersionResponse?> GetDocumentTypeVersionAsync(string accessToken, int documentTypeId, int versionId);
    Task<NotificationResponse?> GetNotificationsAsync(string accessToken, NotificationQueryParameters queryParameters);
    Task<TaxpayerValidationResponse?> ValidateTaxpayerTinAsync(string accessToken, string tin, string idType, string idValue);
    Task<DocumentSubmissionResponse?> SubmitDocumentsAsync(string accessToken, List<DocumentSubmissionRequest> documents);
    Task<CancelDocumentResponse?> CancelDocumentAsync(string accessToken, string documentUuid, string reason);
    Task<RejectDocumentResponse?> RejectDocumentAsync(string accessToken, string documentUuid, string reason);
    Task<GetRecentDocumentsResponse?> GetRecentDocumentsAsync(string accessToken, GetRecentDocumentsRequest request);
    Task<GetDocumentResponse?> GetDocumentAsync(string accessToken, string documentUuid, string format);
    Task<DocumentDetailsResponse?> GetDocumentDetailsAsync(string accessToken, string documentUuid);
    Task<SearchDocumentsResponse?> SearchDocumentsAsync(string accessToken, SearchDocumentsRequest request);
    Task<SearchTaxpayerTinResponse?> SearchTaxpayerTinAsync(string accessToken, SearchTaxpayerTinRequest request);

}
