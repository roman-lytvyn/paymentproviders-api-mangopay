using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllClientWalletsResponseArrayClientWalletsItems
{
    [JsonProperty("Object (Client Wallet)")]
    public ListAllClientWalletsResponseArrayClientWalletsItemsObjectClientWallet? ObjectClientWallet { get; set; }
}
