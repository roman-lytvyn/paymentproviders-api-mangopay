using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayPayInsApi
{
    [Get("/v2.01/payins/{payInId}")]
    Task<ApiResponse<ViewAPayInResponse>> GetPayIn(string payInId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
