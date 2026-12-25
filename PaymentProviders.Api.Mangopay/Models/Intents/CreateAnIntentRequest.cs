using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentRequest
{
    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("PlatformFeesAmount")]
    public long? PlatformFeesAmount { get; set; }

    [JsonProperty("ExternalData")]
    public ExternalProcessingDateExternalProviderReferenceExternalMerchantReference2? ExternalData { get; set; }

    [JsonProperty("Buyer")]
    public BuyerId? Buyer { get; set; }

    [JsonProperty("LineItems")]
    public List<CreateAnIntentRequestLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
