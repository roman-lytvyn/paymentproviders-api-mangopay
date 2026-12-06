using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIntentResponseCapturesItemsLineItemsItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }
}
