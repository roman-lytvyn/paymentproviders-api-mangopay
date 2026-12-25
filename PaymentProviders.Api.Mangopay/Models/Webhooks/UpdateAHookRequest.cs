using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateAHookRequest
{
    [JsonProperty("Url")]
    public string? Url { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
