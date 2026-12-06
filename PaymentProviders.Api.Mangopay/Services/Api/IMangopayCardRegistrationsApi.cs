using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayCardRegistrationsApi
{
    [Post("/v2.01/cardregistrations")]
    Task<ApiResponse<CardRegistrationResponse>> CreateCardRegistration([Body] CreateACardRegistrationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cardregistrations/{cardRegistrationId}")]
    Task<ApiResponse<CardRegistrationResponse>> GetCardRegistration(string cardRegistrationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/cardregistrations/{cardRegistrationId}")]
    Task<ApiResponse<CardRegistrationResponse>> UpdateCardRegistration(string cardRegistrationId, [Body] UpdateACardRegistrationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
