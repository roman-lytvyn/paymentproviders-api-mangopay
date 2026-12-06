using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayApiResponsesApi
{
    [Get("/v2.01/responses/{idempotencyKey}")]
    Task<ApiResponse<ViewAnApiResponse>> GetApiResponse(string idempotencyKey, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
