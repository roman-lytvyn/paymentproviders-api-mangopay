using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForAPayoutResponseArrayRefundsItems
{
    [JsonProperty("Object (Refund)")]
    public PayoutRefundResponse? ObjectRefund { get; set; }
}
