using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnAccessTokenForCheckoutSdkFeaturesRequest
{
    [JsonProperty("clientId")]
    public string? ClientId { get; set; }

    [JsonProperty("claims")]
    public CreateAnAccessTokenForCheckoutSdkFeaturesRequestClaims? Claims { get; set; }
}
