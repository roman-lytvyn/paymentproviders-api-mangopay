using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ConversionRatesService
{
    private readonly MangopayTransport _transport;

    internal ConversionRatesService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewAnIndicativeConversionRateResponse>> GetConversionRateAsync(string debitedCurrency, string creditedCurrency, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionRatesApi.GetConversionRate(debitedCurrency, creditedCurrency, _transport.Headers(requestOptions), cancellationToken));
}
