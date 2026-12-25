using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllEventsResponse
{
    [JsonProperty("Array (Events)")]
    public List<ListAllEventsResponseArrayEventsItems>? ArrayEvents { get; set; }
}
