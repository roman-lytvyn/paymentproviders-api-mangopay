using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class MultibancoService
{
    private readonly MangopayTransport _transport;

    internal MultibancoService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<MultibancoPayInResponse>> CreateMultibancoPayInAsync(CreateAMultibancoPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MultibancoApi.CreateMultibancoPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
