using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListWalletsForAUserResponseArrayWalletsItems
{
    [JsonProperty("Object (Wallet)")]
    public ListWalletsForAUserResponseArrayWalletsItemsObjectWallet? ObjectWallet { get; set; }
}
