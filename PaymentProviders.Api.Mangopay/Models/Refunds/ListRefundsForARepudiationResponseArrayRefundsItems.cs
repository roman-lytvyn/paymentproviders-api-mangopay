using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForARepudiationResponseArrayRefundsItems
{
    [JsonProperty("Object (Refund)")]
    public RepudiationRefundResponse? ObjectRefund { get; set; }
}
