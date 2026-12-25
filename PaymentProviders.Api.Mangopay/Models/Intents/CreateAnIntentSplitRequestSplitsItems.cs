using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentSplitRequestSplitsItems
{
    [JsonProperty("LineItemId")]
    public string? LineItemId { get; set; }

    [JsonProperty("SplitAmount")]
    public long? SplitAmount { get; set; }

    [JsonProperty("FeesAmount")]
    public long? FeesAmount { get; set; }

    [JsonProperty("TransferDate")]
    public long? TransferDate { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("SplitOriginWalletId")]
    public string? SplitOriginWalletId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
