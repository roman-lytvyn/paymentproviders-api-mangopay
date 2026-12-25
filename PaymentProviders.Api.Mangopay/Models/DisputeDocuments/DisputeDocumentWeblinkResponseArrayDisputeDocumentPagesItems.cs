using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class DisputeDocumentWeblinkResponseArrayDisputeDocumentPagesItems
{
    [JsonProperty("Object (Page)")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? ObjectPage { get; set; }
}
