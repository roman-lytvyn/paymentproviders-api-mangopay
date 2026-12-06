using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class BancontactService
{
    private readonly MangopayTransport _transport;

    internal BancontactService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<BancontactPayInResponse>> CreateBancontactPayInAsync(CreateABancontactPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BancontactApi.CreateBancontactPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
