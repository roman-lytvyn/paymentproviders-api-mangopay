using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ApplePayService
{
    private readonly MangopayTransport _transport;

    internal ApplePayService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ApplePayPayInResponse>> CreateApplePayPayInAsync(CreateAnApplePayPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayApi.CreateApplePayPayIn(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecurringApplePayPayInResponse>> CreateRecurringApplePayPayInAsync(RecurringApplePayPayinsCreateRecurringApplePayPayinRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayApi.CreateRecurringApplePayPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
