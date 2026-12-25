using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CountryAuthorizationsResponse
{
    [JsonProperty("CountryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("CountryName")]
    public string? CountryName { get; set; }

    [JsonProperty("Authorization")]
    public CountryAuthorizationsResponseAuthorization? Authorization { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }
}
