using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnAccessTokenForTheRecipientsEmbeddedExperienceRequest
{
    [JsonProperty("clientId")]
    public string? ClientId { get; set; }

    [JsonProperty("claims")]
    public CreateAnAccessTokenForTheRecipientsEmbeddedExperienceRequestClaims? Claims { get; set; }
}
