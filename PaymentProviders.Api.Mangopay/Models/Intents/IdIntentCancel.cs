using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IdIntentCancel
{
    [JsonProperty("Id")]
    public string? Id { get; set; }
}
