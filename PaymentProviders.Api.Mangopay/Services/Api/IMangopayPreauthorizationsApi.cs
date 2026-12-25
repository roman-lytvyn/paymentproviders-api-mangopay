using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayPreauthorizationsApi
{
    [Post("/v2.01/preauthorizations/card/direct")]
    Task<ApiResponse<PreauthorizationResponse>> CreatePreauthorization([Body] CreateAPreauthorizationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/preauthorizations/{preauthorizationId}")]
    Task<ApiResponse<PreauthorizationResponse>> GetPreauthorization(string preauthorizationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/preauthorizations/{preauthorizationId}")]
    Task<ApiResponse<CancelOrValidateAPreauthorizationResponse>> CancelValidatePreauthorization(string preauthorizationId, [Body] CancelAnExtendedPreauthorizationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cards/{cardId}/preauthorizations")]
    Task<ApiResponse<ListPreauthorizationsForACardResponse>> ListPreauthorizationsCard(string cardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/preauthorizations")]
    Task<ApiResponse<ListPreauthorizationsForACardResponse>> ListPreauthorizationsUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/preauthorized/direct")]
    Task<ApiResponse<PreauthorizedPayInResponse>> CreatePreauthorizedPayIn([Body] CreateAPreauthorizedPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
