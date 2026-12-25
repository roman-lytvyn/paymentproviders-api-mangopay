using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllIntentsResponseItemsExternalData
{
    [JsonProperty("ExternalProcessingDate")]
    public long? ExternalProcessingDate { get; set; }

    [JsonProperty("ExternalProviderReference")]
    public string? ExternalProviderReference { get; set; }

    [JsonProperty("ExternalProviderName")]
    public string? ExternalProviderName { get; set; }

    [JsonProperty("ExternalProviderPaymentMethod")]
    public string? ExternalProviderPaymentMethod { get; set; }
}
