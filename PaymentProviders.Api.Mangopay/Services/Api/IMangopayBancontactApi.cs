using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayBancontactApi
{
    [Post("/v2.01/payins/payment-methods/bancontact")]
    Task<ApiResponse<BancontactPayInResponse>> CreateBancontactPayIn([Body] CreateABancontactPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
