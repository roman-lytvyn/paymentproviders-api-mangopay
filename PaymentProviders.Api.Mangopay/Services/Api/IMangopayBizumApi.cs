using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayBizumApi
{
    [Post("/v2.01/payins/payment-methods/bizum")]
    Task<ApiResponse<BizumPayInResponse>> CreateBizumPayIn([Body] CreateABizumPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
