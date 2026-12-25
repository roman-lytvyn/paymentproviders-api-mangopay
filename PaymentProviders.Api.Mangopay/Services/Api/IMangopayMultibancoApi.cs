using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayMultibancoApi
{
    [Post("/v2.01/payins/payment-methods/multibanco")]
    Task<ApiResponse<MultibancoPayInResponse>> CreateMultibancoPayIn([Body] CreateAMultibancoPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
