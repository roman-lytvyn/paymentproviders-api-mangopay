using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class QuoteUserMarginRequest
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Value")]
    public decimal? Value { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }
}
