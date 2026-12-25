using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IntentSplitsResponseSplitsItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("LineItemId")]
    public string? LineItemId { get; set; }

    [JsonProperty("SellerId")]
    public string? SellerId { get; set; }

    [JsonProperty("WalletId")]
    public string? WalletId { get; set; }

    [JsonProperty("SplitAmount")]
    public long? SplitAmount { get; set; }

    [JsonProperty("FeesAmount")]
    public long? FeesAmount { get; set; }

    [JsonProperty("TransferDate")]
    public long? TransferDate { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("SplitOriginWalletId")]
    public string? SplitOriginWalletId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
