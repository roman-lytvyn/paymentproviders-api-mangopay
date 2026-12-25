using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class EventsService
{
    private readonly MangopayTransport _transport;

    internal EventsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListAllEventsResponse>> ListEventsAsync(string eventType, EventsListEventsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.ListEvents(MangopayQuery.From(options?.ToQuery()).Add("EventType", eventType).Values, _transport.Headers(requestOptions), cancellationToken));
}
