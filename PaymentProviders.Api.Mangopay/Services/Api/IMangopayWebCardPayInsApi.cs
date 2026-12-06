using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayWebCardPayInsApi
{
    [Post("/v2.01/payins/card/web")]
    Task<ApiResponse<WebCardPayInResponse>> CreateWebCardPayIn([Body] CreateAWebCardPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/payins/card/web/{payInId}/extended")]
    Task<ApiResponse<ViewCardDetailsForAWebCardPayInResponse>> GetCardDetailsWebCardPayIn(string payInId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
