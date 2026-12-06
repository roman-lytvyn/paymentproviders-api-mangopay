using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayRecurringCardPayInsApi
{
    [Post("/v2.01/payins/recurring/card/direct")]
    Task<ApiResponse<RecurringCardPayInResponse>> CreateRecurringCardPayIn([Body] RecurringCardPayinsCreateRecurringCardPayinRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
