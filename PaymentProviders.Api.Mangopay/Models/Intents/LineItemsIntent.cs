using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LineItemsIntent
{
    [JsonProperty("Seller")]
    public AuthorIdWalletIdFeesAmount? Seller { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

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
    public LineItemsIntentShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("CapturedAmount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("RefundedAmount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("DisputedAmount")]
    public long? DisputedAmount { get; set; }

    [JsonProperty("SplitAmount")]
    public long? SplitAmount { get; set; }

    [JsonProperty("CancelledAmount")]
    public long? CancelledAmount { get; set; }

    [JsonProperty("TotalLineItemAmount")]
    public long? TotalLineItemAmount { get; set; }

    [JsonProperty("UnfundedSellerAmount")]
    public long? UnfundedSellerAmount { get; set; }

    [JsonProperty("SplitOriginWalletId")]
    public string? SplitOriginWalletId { get; set; }
}
