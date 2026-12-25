using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class SwishService
{
    private readonly MangopayTransport _transport;

    internal SwishService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<SwishPayInResponse>> CreateSwishPayInAsync(CreateASwishPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SwishApi.CreateSwishPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
