using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class KlarnaService
{
    private readonly MangopayTransport _transport;

    internal KlarnaService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<KlarnaPayInResponse>> CreateKlarnaPayInAsync(CreateAKlarnaPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KlarnaApi.CreateKlarnaPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
