using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopaySwishApi
{
    [Post("/v2.01/payins/payment-methods/swish")]
    Task<ApiResponse<SwishPayInResponse>> CreateSwishPayIn([Body] CreateASwishPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
