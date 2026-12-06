using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IdIntentDispute
{
    [JsonProperty("Id")]
    public string? Id { get; set; }
}
