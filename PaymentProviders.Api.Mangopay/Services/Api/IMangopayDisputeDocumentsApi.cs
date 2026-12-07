using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayDisputeDocumentsApi
{
    [Get("/v2.01/disputes/{disputeId}/documents")]
    Task<ApiResponse<ListAllDisputeDocumentsResponse>> ListDocumentsDispute(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/disputes/{disputeId}/documents")]
    Task<ApiResponse<DisputeDocumentResponse>> CreateDisputeDocument(string disputeId, [Body] CreateADisputeDocumentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/dispute-documents/{disputeDocumentId}")]
    Task<ApiResponse<DisputeDocumentResponse>> GetDisputeDocument(string disputeDocumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/disputes/{disputeId}/documents/{disputeDocumentId}")]
    Task<ApiResponse<DisputeDocumentResponse>> SubmitDisputeDocument(string disputeId, string disputeDocumentId, [Body] SubmitADisputeDocumentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/dispute-documents")]
    Task<ApiResponse<ListAllDisputeDocumentsResponse>> ListDisputeDocuments([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/disputes/{disputeId}/documents/{disputeDocumentId}/pages")]
    Task<ApiResponse<Dictionary<string, dynamic>>> CreateDisputeDocumentPage(string disputeId, string disputeDocumentId, [Body] UploadAClientLogoRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/dispute-documents/{disputeDocumentId}/consult")]
    Task<ApiResponse<DisputeDocumentWeblinkResponse>> CreateWeblinkToViewDisputeDocumentPages(string disputeDocumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
