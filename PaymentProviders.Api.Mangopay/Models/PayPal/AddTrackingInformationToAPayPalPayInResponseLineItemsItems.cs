using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AddTrackingInformationToAPayPalPayInResponseLineItemsItems
{
    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("Quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("UnitAmount")]
    public long? UnitAmount { get; set; }

    [JsonProperty("TaxAmount")]
    public long? TaxAmount { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("Category")]
    public string? Category { get; set; }
}
