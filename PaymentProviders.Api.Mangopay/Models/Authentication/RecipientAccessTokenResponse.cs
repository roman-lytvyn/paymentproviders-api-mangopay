using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecipientAccessTokenResponse
{
    [JsonProperty("access_token")]
    public string? AccessToken { get; set; }

    [JsonProperty("token_type")]
    public string? TokenType { get; set; }

    [JsonProperty("expires_in")]
    public long? ExpiresIn { get; set; }

    [JsonProperty("scope")]
    public string? Scope { get; set; }
}
