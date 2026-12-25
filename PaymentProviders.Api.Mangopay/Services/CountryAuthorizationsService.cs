using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class CountryAuthorizationsService
{
    private readonly MangopayTransport _transport;

    internal CountryAuthorizationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CountryAuthorizationsResponse>> GetAuthorizationsCountryAsync(string countryCode, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CountryAuthorizationsApi.GetAuthorizationsCountry(countryCode, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAuthorizationsForAllCountriesResponse>> ListAuthorizationsCountriesAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CountryAuthorizationsApi.ListAuthorizationsCountries(_transport.Headers(requestOptions), cancellationToken));
}
