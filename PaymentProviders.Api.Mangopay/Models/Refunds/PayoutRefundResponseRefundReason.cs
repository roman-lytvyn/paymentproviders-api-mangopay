using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PayoutRefundResponseRefundReason
{
    [JsonProperty("RefundReasonMessage")]
    public string? RefundReasonMessage { get; set; }

    [JsonProperty("RefundReasonType")]
    public string? RefundReasonType { get; set; }
}
