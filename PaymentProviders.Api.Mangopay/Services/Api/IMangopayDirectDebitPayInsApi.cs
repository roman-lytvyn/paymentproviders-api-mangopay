using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayDirectDebitPayInsApi
{
    [Post("/v2.01/payins/directdebit/direct")]
    Task<ApiResponse<DirectDebitPayInResponse>> CreateDirectDebitPayIn([Body] CreateADirectDebitPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
