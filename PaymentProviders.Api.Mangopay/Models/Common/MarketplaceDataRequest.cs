using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class MarketplaceDataRequest
{
    [JsonProperty("ForeignRetailerIndicator")]
    public bool? ForeignRetailerIndicator { get; set; }

    [JsonProperty("ForeignRetailerAmount")]
    public MarketplaceDataRequestForeignRetailerAmount? ForeignRetailerAmount { get; set; }
}
