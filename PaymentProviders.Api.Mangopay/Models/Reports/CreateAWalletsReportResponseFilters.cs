using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAWalletsReportResponseFilters
{
    [JsonProperty("BeforeDate")]
    public long? BeforeDate { get; set; }

    [JsonProperty("AfterDate")]
    public long? AfterDate { get; set; }

    [JsonProperty("OwnerId")]
    public string? OwnerId { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("MinBalanceAmount")]
    public long? MinBalanceAmount { get; set; }

    [JsonProperty("MinBalanceCurrency")]
    public string? MinBalanceCurrency { get; set; }

    [JsonProperty("MaxBalanceAmount")]
    public long? MaxBalanceAmount { get; set; }

    [JsonProperty("MaxBalanceCurrency")]
    public string? MaxBalanceCurrency { get; set; }
}
