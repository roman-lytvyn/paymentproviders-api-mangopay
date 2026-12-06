using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputesResponseArrayDisputesItems
{
    [JsonProperty("Object (Dispute)")]
    public ListAllDisputesResponseArrayDisputesItemsObjectDispute? ObjectDispute { get; set; }
}
