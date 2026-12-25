using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentRequestLineItemsItemsShippingAddress
{
    [JsonProperty("AddressLine1")]
    public string? AddressLine1 { get; set; }

    [JsonProperty("AddressLine2")]
    public string? AddressLine2 { get; set; }

    [JsonProperty("City")]
    public string? City { get; set; }

    [JsonProperty("Region")]
    public string? Region { get; set; }

    [JsonProperty("PostalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }
}
