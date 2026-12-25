using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CancelAnIntentRequest
{
    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("PlatformFeesAmount")]
    public long? PlatformFeesAmount { get; set; }

    [JsonProperty("ExternalData")]
    public CancelAnIntentRequestExternalData? ExternalData { get; set; }

    [JsonProperty("LineItems")]
    public List<CancelAnIntentRequestLineItemsItems>? LineItems { get; set; }
}
