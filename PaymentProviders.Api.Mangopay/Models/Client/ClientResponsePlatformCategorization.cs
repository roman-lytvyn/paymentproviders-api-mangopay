using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ClientResponsePlatformCategorization
{
    [JsonProperty("BusinessType")]
    public string? BusinessType { get; set; }

    [JsonProperty("Sector")]
    public string? Sector { get; set; }
}
