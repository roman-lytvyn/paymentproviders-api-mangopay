using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListCardsForAFingerprintResponseArrayCardsItems
{
    [JsonProperty("Card")]
    public ListCardsForAFingerprintResponseArrayCardsItemsCard? Card { get; set; }
}
