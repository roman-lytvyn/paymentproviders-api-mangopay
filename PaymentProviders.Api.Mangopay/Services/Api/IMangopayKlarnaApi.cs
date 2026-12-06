using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayKlarnaApi
{
    [Post("/v2.01/payins/payment-methods/klarna")]
    Task<ApiResponse<KlarnaPayInResponse>> CreateKlarnaPayIn([Body] CreateAKlarnaPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
