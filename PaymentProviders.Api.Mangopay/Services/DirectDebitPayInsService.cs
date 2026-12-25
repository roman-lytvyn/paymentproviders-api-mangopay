using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class DirectDebitPayInsService
{
    private readonly MangopayTransport _transport;

    internal DirectDebitPayInsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<DirectDebitPayInResponse>> CreateDirectDebitPayInAsync(CreateADirectDebitPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectDebitPayInsApi.CreateDirectDebitPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
