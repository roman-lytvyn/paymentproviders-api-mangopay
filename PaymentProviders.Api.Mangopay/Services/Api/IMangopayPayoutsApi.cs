using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayPayoutsApi
{
    [Post("/v2.01/payouts/bankwire")]
    Task<ApiResponse<CreatePayoutResponse>> CreatePayout([Body] CreateAPayoutRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/payouts/bankwire/{payoutId}")]
    Task<ApiResponse<PayoutWithModeAppliedResponse>> GetPayoutCheckModeApplied(string payoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/payouts/{payoutId}")]
    Task<ApiResponse<PayoutWithoutModeAppliedResponse>> GetPayout(string payoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payouts/reachability")]
    Task<ApiResponse<InstantPayoutEligibilityResponse>> CheckInstantPayoutEligibility([Body] CheckInstantPayoutEligibilityRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
