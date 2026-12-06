using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class MarginsResponse
{
    [JsonProperty("Mangopay")]
    public MarginsResponseMangopay? Mangopay { get; set; }

    [JsonProperty("User")]
    public MarginsResponseUser? User { get; set; }
}
