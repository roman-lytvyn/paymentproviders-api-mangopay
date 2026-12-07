using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayIdvSessionsApi
{
    [Get("/v2.01/users/{userId}/identity-verifications")]
    Task<ApiResponse<ListIDVSessionsForAUserResponse>> ListIdvSessionsUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/identity-verifications")]
    Task<ApiResponse<CreateAnIDVSessionResponse>> CreateIdvSession(string userId, [Body] CreateAnIDVSessionRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/identity-verifications/{idvSessionId}")]
    Task<ApiResponse<ViewAnIDVSessionResponse>> GetIdvSession(string idvSessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/identity-verifications/{idvSessionId}/pscs/{pscId}/retry")]
    Task<ApiResponse<RetryPscSessionResponse>> RetryPscSession(string idvSessionId, string pscId, [Body] Dictionary<string, dynamic>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/pscs")]
    Task<ApiResponse<List<PSCSessionListItem>>> ListPscSessionsUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
