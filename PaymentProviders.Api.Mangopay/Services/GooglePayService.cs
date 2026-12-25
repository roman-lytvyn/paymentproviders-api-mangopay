using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class GooglePayService
{
    private readonly MangopayTransport _transport;

    internal GooglePayService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<GooglePayPayInResponse>> CreateGooglePayPayInAsync(CreateAGooglePayPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GooglePayApi.CreateGooglePayPayIn(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecurringGooglePayPayInResponse>> CreateRecurringGooglePayPayInAsync(RecurringGooglePayPayinsCreateRecurringGooglePayPayinRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GooglePayApi.CreateRecurringGooglePayPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
