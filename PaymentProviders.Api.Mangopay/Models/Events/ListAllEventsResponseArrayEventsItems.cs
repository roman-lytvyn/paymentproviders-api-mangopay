using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllEventsResponseArrayEventsItems
{
    [JsonProperty("Object")]
    public EventResponse? Object { get; set; }
}
