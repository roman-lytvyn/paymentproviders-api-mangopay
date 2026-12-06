using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DisputeDocumentWeblinkResponse
{
    [JsonProperty("Array (Dispute Document Pages)")]
    public List<DisputeDocumentWeblinkResponseArrayDisputeDocumentPagesItems>? ArrayDisputeDocumentPages { get; set; }
}
