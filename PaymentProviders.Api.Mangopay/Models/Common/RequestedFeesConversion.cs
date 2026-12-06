using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RequestedFeesConversion
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Value")]
    public long? Value { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }
}
