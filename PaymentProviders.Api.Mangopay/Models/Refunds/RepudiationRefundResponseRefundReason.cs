using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RepudiationRefundResponseRefundReason
{
    [JsonProperty("RefundReasonMessage")]
    public string? RefundReasonMessage { get; set; }

    [JsonProperty("RefundReasonType")]
    public string? RefundReasonType { get; set; }
}
