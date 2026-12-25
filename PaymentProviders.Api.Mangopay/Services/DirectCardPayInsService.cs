using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class DirectCardPayInsService
{
    private readonly MangopayTransport _transport;

    internal DirectCardPayInsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<DirectCardPayInResponse>> CreateDirectCardPayInAsync(CreateADirectCardPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectCardPayInsApi.CreateDirectCardPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
