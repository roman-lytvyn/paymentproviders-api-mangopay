using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LookUpMetadataForAPaymentMethodRequest
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Bin")]
    public string? Bin { get; set; }

    [JsonProperty("Token")]
    public string? Token { get; set; }
}
