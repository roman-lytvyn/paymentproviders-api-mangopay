using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnAccessTokenForCheckoutSdkFeaturesRequestClaims
{
    [JsonProperty("userId")]
    public string? UserId { get; set; }
}
