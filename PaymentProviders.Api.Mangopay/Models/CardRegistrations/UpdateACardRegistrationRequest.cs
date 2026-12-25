using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateACardRegistrationRequest
{
    [JsonProperty("RegistrationData")]
    public string? RegistrationData { get; set; }

    [JsonProperty("CardHolderName")]
    public string? CardHolderName { get; set; }
}
