using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class EventResponse
{
    [JsonProperty("ResourceId")]
    public string? ResourceId { get; set; }

    [JsonProperty("Date")]
    public long? Date { get; set; }

    [JsonProperty("EventType")]
    public string? EventType { get; set; }
}
