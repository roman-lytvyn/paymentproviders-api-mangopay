using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIDVSessionRequest
{
    [JsonProperty("ReturnUrl")]
    public string? ReturnUrl { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("SessionLanguage")]
    public string? SessionLanguage { get; set; }
}
