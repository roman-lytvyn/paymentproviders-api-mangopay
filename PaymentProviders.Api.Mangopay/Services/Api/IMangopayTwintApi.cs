using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayTwintApi
{
    [Post("/v2.01/payins/payment-methods/twint")]
    Task<ApiResponse<TwintPayInResponse>> CreateTwintPayIn([Body] CreateATwintPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
