using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AuthenticationResult
{
    [JsonProperty("AuthenticationType")]
    public string? AuthenticationType { get; set; }
}
