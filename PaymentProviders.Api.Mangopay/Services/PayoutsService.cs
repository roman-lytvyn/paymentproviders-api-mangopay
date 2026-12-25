using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class PayoutsService
{
    private readonly MangopayTransport _transport;

    internal PayoutsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CreatePayoutResponse>> CreatePayoutAsync(CreateAPayoutRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.CreatePayout(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PayoutWithModeAppliedResponse>> GetPayoutCheckModeAppliedAsync(string payoutId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.GetPayoutCheckModeApplied(payoutId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PayoutWithoutModeAppliedResponse>> GetPayoutAsync(string payoutId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.GetPayout(payoutId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<InstantPayoutEligibilityResponse>> CheckInstantPayoutEligibilityAsync(CheckInstantPayoutEligibilityRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.CheckInstantPayoutEligibility(request, _transport.Headers(requestOptions), cancellationToken));
}
