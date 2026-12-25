using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentRequestLineItemsItems
{
    [JsonProperty("Seller")]
    public AuthorIdWalletIdFeesAmount? Seller { get; set; }

    [JsonProperty("Sku")]
    public string? Sku { get; set; }

    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("Quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("UnitAmount")]
    public long? UnitAmount { get; set; }

    [JsonProperty("TaxAmount")]
    public long? TaxAmount { get; set; }

    [JsonProperty("DiscountAmount")]
    public long? DiscountAmount { get; set; }

    [JsonProperty("Category")]
    public string? Category { get; set; }

    [JsonProperty("ShippingAddress")]
    public CreateAnIntentRequestLineItemsItemsShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("SplitOriginWalletId")]
    public string? SplitOriginWalletId { get; set; }
}
