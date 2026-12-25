using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllHooksResponseArrayHooksItemsHook
{
    [JsonProperty("Url")]
    public string? Url { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("Validity")]
    public string? Validity { get; set; }

    [JsonProperty("EventType")]
    public string? EventType { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }
}
