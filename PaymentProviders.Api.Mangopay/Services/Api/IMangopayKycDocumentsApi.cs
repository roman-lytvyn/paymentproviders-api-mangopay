using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayKycDocumentsApi
{
    [Get("/v2.01/users/{userId}/kyc/documents")]
    Task<ApiResponse<ListAllKYCDocumentsResponse>> ListKycDocumentsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/kyc/documents")]
    Task<ApiResponse<KYCDocumentResponse>> CreateKycDocument(string userId, [Body] CreateAKYCDocumentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/kyc/documents/{kycDocumentId}/pages")]
    Task<ApiResponse<Dictionary<string, dynamic>>> CreateKycDocumentPage(string userId, string kycDocumentId, [Body] UploadAClientLogoRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/users/{userId}/kyc/documents/{kycDocumentId}")]
    Task<ApiResponse<KYCDocumentResponse>> SubmitKycDocument(string userId, string kycDocumentId, [Body] SubmitAKYCDocumentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/kyc/documents/{kycDocumentId}")]
    Task<ApiResponse<KYCDocumentResponse>> GetKycDocument(string kycDocumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/kyc/documents")]
    Task<ApiResponse<ListAllKYCDocumentsResponse>> ListKycDocuments([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
