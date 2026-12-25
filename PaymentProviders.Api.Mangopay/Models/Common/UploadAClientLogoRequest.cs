using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UploadAClientLogoRequest
{
    [JsonProperty("File")]
    public string? File { get; set; }
}
