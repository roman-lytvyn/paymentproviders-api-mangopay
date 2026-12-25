using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateACardRegistrationRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }
}
