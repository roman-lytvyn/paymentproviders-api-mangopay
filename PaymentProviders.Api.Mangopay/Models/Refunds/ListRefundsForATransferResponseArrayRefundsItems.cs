using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForATransferResponseArrayRefundsItems
{
    [JsonProperty("Object (Refund)")]
    public TransferRefundResponse? ObjectRefund { get; set; }
}
