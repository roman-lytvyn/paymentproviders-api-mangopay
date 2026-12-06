using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class MbWayService
{
    private readonly MangopayTransport _transport;

    internal MbWayService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<MBWAYPayInResponse>> CreateMbWayPayInAsync(CreateAnMBWAYPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MbWayApi.CreateMbWayPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
