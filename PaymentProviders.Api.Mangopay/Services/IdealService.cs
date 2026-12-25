using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class IdealService
{
    private readonly MangopayTransport _transport;

    internal IdealService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<IDEALPayInResponse>> CreateIdealPayInAsync(CreateAnIDEALPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdealApi.CreateIdealPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
