using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentCaptureRequest
{
    [JsonProperty("ExternalData")]
    public ExternalProcessingDateExternalProviderReferenceExternalMerchantReference2? ExternalData { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("PlatformFeesAmount")]
    public long? PlatformFeesAmount { get; set; }

    [JsonProperty("LineItems")]
    public List<CreateAnIntentCaptureRequestLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
