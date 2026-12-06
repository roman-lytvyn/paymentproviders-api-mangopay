using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentDisputeRequestLineItemsItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }
}
