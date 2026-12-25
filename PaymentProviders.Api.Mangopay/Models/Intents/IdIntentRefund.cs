using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IdIntentRefund
{
    [JsonProperty("Id")]
    public string? Id { get; set; }
}
