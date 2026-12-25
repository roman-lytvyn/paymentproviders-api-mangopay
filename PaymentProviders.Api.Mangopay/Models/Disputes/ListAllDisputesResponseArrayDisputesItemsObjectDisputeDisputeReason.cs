using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputesResponseArrayDisputesItemsObjectDisputeDisputeReason
{
    [JsonProperty("DisputeReasonType")]
    public string? DisputeReasonType { get; set; }

    [JsonProperty("DisputeReasonMessage")]
    public string? DisputeReasonMessage { get; set; }
}
