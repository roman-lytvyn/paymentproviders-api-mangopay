using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SettlementResponse
{
    [JsonProperty("SettlementId")]
    public string? SettlementId { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("SettlementDate")]
    public long? SettlementDate { get; set; }

    [JsonProperty("ExternalProviderName")]
    public string? ExternalProviderName { get; set; }

    [JsonProperty("DeclaredIntentAmount")]
    public long? DeclaredIntentAmount { get; set; }

    [JsonProperty("ExternalProcessorFeesAmount")]
    public long? ExternalProcessorFeesAmount { get; set; }

    [JsonProperty("ActualSettlementAmount")]
    public long? ActualSettlementAmount { get; set; }

    [JsonProperty("FundsMissingAmount")]
    public long? FundsMissingAmount { get; set; }

    [JsonProperty("FileName")]
    public string? FileName { get; set; }
}
