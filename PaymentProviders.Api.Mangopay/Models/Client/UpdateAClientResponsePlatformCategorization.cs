using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateAClientResponsePlatformCategorization
{
    [JsonProperty("BusinessType")]
    public string? BusinessType { get; set; }

    [JsonProperty("Sector")]
    public string? Sector { get; set; }
}
