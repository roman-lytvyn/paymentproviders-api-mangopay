using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputeDocumentsResponseArrayDisputeDocumentsItems
{
    [JsonProperty("Object (Dispute document)")]
    public ListAllDisputeDocumentsResponseArrayDisputeDocumentsItemsObjectDisputeDocument? ObjectDisputeDocument { get; set; }
}
