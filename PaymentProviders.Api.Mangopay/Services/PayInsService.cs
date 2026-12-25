using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class PayInsService
{
    private readonly MangopayTransport _transport;

    internal PayInsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewAPayInResponse>> GetPayInAsync(string payInId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayInsApi.GetPayIn(payInId, _transport.Headers(requestOptions), cancellationToken));
}
