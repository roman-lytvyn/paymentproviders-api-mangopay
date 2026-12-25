using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnAccessTokenForTheRecipientsEmbeddedExperienceRequestClaims
{
    [JsonProperty("userId")]
    public string? UserId { get; set; }
}
