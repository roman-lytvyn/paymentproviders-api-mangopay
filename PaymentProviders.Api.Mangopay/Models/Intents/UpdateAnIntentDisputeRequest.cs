using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateAnIntentDisputeRequest
{
    [JsonProperty("Decision")]
    public string? Decision { get; set; }
}
