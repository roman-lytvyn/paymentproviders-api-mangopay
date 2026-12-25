using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayCountryAuthorizationsApi
{
    [Get("/v2.01/countries/{countryCode}/authorizations")]
    Task<ApiResponse<CountryAuthorizationsResponse>> GetAuthorizationsCountry(string countryCode, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/countries/authorizations")]
    Task<ApiResponse<ListAuthorizationsForAllCountriesResponse>> ListAuthorizationsCountries([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
