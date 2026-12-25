using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForAPayInResponseArrayRefundsItems
{
    [JsonProperty("Object (Refund)")]
    public PayInRefundResponse? ObjectRefund { get; set; }
}
