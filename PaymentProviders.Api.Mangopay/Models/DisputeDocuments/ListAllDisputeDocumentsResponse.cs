using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputeDocumentsResponse
{
    [JsonProperty("Array (Dispute documents)")]
    public List<ListAllDisputeDocumentsResponseArrayDisputeDocumentsItems>? ArrayDisputeDocuments { get; set; }
}
