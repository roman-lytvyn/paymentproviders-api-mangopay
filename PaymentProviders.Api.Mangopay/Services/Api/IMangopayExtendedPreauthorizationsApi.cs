using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayExtendedPreauthorizationsApi
{
    [Post("/v2.01/extended-preauthorizations/card/direct")]
    Task<ApiResponse<CardExtendedPreauthorizationResponse>> CreateCardExtendedPreauthorization([Body] CreateACardExtendedPreauthorizationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/extended-preauthorizations/{extendedPreauthorizationId}")]
    Task<ApiResponse<ExtendedPreauthorizationResponse>> GetExtendedPreauthorization(string extendedPreauthorizationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/extended-preauthorizations/{extendedPreauthorizationId}")]
    Task<ApiResponse<ExtendedPreauthorizationResponse>> CancelExtendedPreauthorization(string extendedPreauthorizationId, [Body] CancelAnExtendedPreauthorizationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cards/{cardId}/extended-preauthorizations")]
    Task<ApiResponse<List<ExtendedPreauthorizationResponse>>> ListExtendedPreauthorizationsCard(string cardId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/extended-preauthorizations")]
    Task<ApiResponse<List<ExtendedPreauthorizationResponse>>> ListExtendedPreauthorizationsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/extended-preauthorized/direct/full-capture")]
    Task<ApiResponse<ExtendedPreauthorizedPayInResponse>> CreateExtendedPreauthorizedPayIn([Body] CreateAnExtendedPreauthorizedPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
