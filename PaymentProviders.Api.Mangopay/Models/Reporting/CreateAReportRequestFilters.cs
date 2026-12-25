using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAReportRequestFilters
{
    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("WalletId")]
    public string? WalletId { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("PaymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("ExternalProviderName")]
    public string? ExternalProviderName { get; set; }

    [JsonProperty("IntentId")]
    public string? IntentId { get; set; }

    [JsonProperty("Scheduled")]
    public bool? Scheduled { get; set; }
}
