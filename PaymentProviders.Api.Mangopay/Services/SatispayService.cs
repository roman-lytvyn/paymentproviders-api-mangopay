using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class SatispayService
{
    private readonly MangopayTransport _transport;

    internal SatispayService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<SatispayPayInResponse>> CreateSatispayPayInAsync(CreateASatispayPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SatispayApi.CreateSatispayPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
