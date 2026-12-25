using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayApplePayApi
{
    [Post("/v2.01/payins/applepay/direct")]
    Task<ApiResponse<ApplePayPayInResponse>> CreateApplePayPayIn([Body] CreateAnApplePayPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/payment-methods/applepay/recurring")]
    Task<ApiResponse<RecurringApplePayPayInResponse>> CreateRecurringApplePayPayIn([Body] RecurringApplePayPayinsCreateRecurringApplePayPayinRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
