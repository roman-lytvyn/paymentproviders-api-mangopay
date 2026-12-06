using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAHookRequest
{
    [JsonProperty("EventType")]
    public string? EventType { get; set; }

    [JsonProperty("Url")]
    public string? Url { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }
}
