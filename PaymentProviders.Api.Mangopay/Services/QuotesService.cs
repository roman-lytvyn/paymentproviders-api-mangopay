using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class QuotesService
{
    private readonly MangopayTransport _transport;

    internal QuotesService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CreateAQuoteResponse>> CreateQuoteAsync(CreateAQuoteRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.QuotesApi.CreateQuote(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewAQuoteResponse>> GetQuoteAsync(string quoteId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.QuotesApi.GetQuote(quoteId, _transport.Headers(requestOptions), cancellationToken));
}
