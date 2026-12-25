using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class MarginsResponseMangopay
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Value")]
    public decimal? Value { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }
}
