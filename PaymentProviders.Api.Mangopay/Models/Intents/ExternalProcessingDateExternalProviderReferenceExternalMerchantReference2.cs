using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ExternalProcessingDateExternalProviderReferenceExternalMerchantReference2
{
    [JsonProperty("ExternalProcessingDate")]
    public long? ExternalProcessingDate { get; set; }

    [JsonProperty("ExternalProviderReference")]
    public string? ExternalProviderReference { get; set; }

    [JsonProperty("ExternalMerchantReference")]
    public string? ExternalMerchantReference { get; set; }

    [JsonProperty("ExternalProviderName")]
    public string? ExternalProviderName { get; set; }

    [JsonProperty("ExternalProviderPaymentMethod")]
    public string? ExternalProviderPaymentMethod { get; set; }
}
