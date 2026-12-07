using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DisputeDocumentWeblinkResponseArrayDisputeDocumentPagesItems
{
    [JsonProperty("Object (Page)")]
    public Dictionary<string, dynamic>? ObjectPage { get; set; }
}
