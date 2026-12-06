using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateADisputeDocumentRequest
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
