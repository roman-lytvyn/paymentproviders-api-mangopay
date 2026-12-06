using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class TwintService
{
    private readonly MangopayTransport _transport;

    internal TwintService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<TwintPayInResponse>> CreateTwintPayInAsync(CreateATwintPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TwintApi.CreateTwintPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
