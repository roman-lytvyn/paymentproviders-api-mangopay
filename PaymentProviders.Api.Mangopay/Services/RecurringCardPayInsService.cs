using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class RecurringCardPayInsService
{
    private readonly MangopayTransport _transport;

    internal RecurringCardPayInsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<RecurringCardPayInResponse>> CreateRecurringCardPayInAsync(RecurringCardPayinsCreateRecurringCardPayinRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringCardPayInsApi.CreateRecurringCardPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
