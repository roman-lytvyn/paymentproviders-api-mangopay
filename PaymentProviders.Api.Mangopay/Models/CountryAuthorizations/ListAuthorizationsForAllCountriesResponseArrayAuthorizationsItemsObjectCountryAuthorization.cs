using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAuthorizationsForAllCountriesResponseArrayAuthorizationsItemsObjectCountryAuthorization
{
    [JsonProperty("CountryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("CountryName")]
    public string? CountryName { get; set; }

    [JsonProperty("Authorization")]
    public ListAuthorizationsForAllCountriesResponseArrayAuthorizationsItemsObjectCountryAuthorizationAuthorization? Authorization { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }
}
