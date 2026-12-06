using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopaySatispayApi
{
    [Post("/v2.01/payins/payment-methods/satispay")]
    Task<ApiResponse<SatispayPayInResponse>> CreateSatispayPayIn([Body] CreateASatispayPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
