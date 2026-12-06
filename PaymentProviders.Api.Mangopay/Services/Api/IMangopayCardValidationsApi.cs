using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayCardValidationsApi
{
    [Post("/v2.01/cards/{cardId}/validation")]
    Task<ApiResponse<CardValidationResponse>> CreateCardValidation(string cardId, [Body] CreateACardValidationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cards/{cardId}/validation/{validationId}")]
    Task<ApiResponse<CardValidationResponse>> GetCardValidation(string cardId, string validationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
