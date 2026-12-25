using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IdTotalLineItemAmountCapturedAmount
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("TotalLineItemAmount")]
    public long? TotalLineItemAmount { get; set; }

    [JsonProperty("CapturedAmount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("RefundedAmount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("DisputedAmount")]
    public long? DisputedAmount { get; set; }

    [JsonProperty("SplitAmount")]
    public long? SplitAmount { get; set; }

    [JsonProperty("UnfundedSellerAmount")]
    public long? UnfundedSellerAmount { get; set; }
}
