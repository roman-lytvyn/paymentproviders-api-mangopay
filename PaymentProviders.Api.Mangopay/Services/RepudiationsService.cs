using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class RepudiationsService
{
    private readonly MangopayTransport _transport;

    internal RepudiationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<RepudiationResponse>> GetRepudiationAsync(string repudiationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RepudiationsApi.GetRepudiation(repudiationId, _transport.Headers(requestOptions), cancellationToken));
}
