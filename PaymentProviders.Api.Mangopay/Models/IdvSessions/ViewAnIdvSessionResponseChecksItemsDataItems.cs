using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIdvSessionResponseChecksItemsDataItems
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Value")]
    public string? Value { get; set; }
}
