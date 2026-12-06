using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayDisputesApi
{
    [Get("/v2.01/disputes/{disputeId}")]
    Task<ApiResponse<DisputeResponse>> GetDispute(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/disputes/{disputeId}")]
    Task<ApiResponse<DisputeResponse>> UpdateDispute(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/disputes/{disputeId}/submit")]
    Task<ApiResponse<DisputeResponse>> SubmitDispute(string disputeId, [Body] SubmitADisputeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/disputes/{disputeId}/close")]
    Task<ApiResponse<DisputeResponse>> CloseDispute(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/disputes")]
    Task<ApiResponse<ListAllDisputesResponse>> ListDisputes([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/disputes/pendingsettlement")]
    Task<ApiResponse<ListAllDisputesResponse>> ListDisputesSettlement([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/payins/{payInId}/disputes")]
    Task<ApiResponse<ListAllDisputesResponse>> ListDisputesPayIn(string payInId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/disputes")]
    Task<ApiResponse<ListAllDisputesResponse>> ListDisputesUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/wallets/{walletId}/disputes")]
    Task<ApiResponse<ListAllDisputesResponse>> ListDisputesWallet(string walletId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
