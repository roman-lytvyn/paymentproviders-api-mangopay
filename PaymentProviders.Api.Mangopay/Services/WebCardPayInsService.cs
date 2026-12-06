using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class WebCardPayInsService
{
    private readonly MangopayTransport _transport;

    internal WebCardPayInsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<WebCardPayInResponse>> CreateWebCardPayInAsync(CreateAWebCardPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebCardPayInsApi.CreateWebCardPayIn(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewCardDetailsForAWebCardPayInResponse>> GetCardDetailsWebCardPayInAsync(string payInId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebCardPayInsApi.GetCardDetailsWebCardPayIn(payInId, _transport.Headers(requestOptions), cancellationToken));
}
