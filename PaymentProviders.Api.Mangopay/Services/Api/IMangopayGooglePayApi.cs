using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayGooglePayApi
{
    [Post("/v2.01/payins/payment-methods/googlepay")]
    Task<ApiResponse<GooglePayPayInResponse>> CreateGooglePayPayIn([Body] CreateAGooglePayPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/payment-methods/googlepay/recurring")]
    Task<ApiResponse<RecurringGooglePayPayInResponse>> CreateRecurringGooglePayPayIn([Body] RecurringGooglePayPayinsCreateRecurringGooglePayPayinRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
