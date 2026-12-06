using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class QuoteFeesRequest
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Value")]
    public long? Value { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [Obsolete("Deprecated by Mangopay.")]
    [JsonProperty("Amount")]
    public long? Amount { get; set; }
}
