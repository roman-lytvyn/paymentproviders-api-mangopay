using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayDirectCardPayInsApi
{
    [Post("/v2.01/payins/card/direct")]
    Task<ApiResponse<DirectCardPayInResponse>> CreateDirectCardPayIn([Body] CreateADirectCardPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
