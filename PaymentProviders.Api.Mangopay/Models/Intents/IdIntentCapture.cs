using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IdIntentCapture
{
    [JsonProperty("Id")]
    public string? Id { get; set; }
}
