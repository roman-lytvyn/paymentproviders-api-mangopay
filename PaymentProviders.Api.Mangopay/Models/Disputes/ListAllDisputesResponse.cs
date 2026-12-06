using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputesResponse
{
    [JsonProperty("Array (Disputes)")]
    public List<ListAllDisputesResponseArrayDisputesItems>? ArrayDisputes { get; set; }
}
