using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIDVSessionResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("HostedUrl")]
    public string? HostedUrl { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ReturnUrl")]
    public string? ReturnUrl { get; set; }
}
