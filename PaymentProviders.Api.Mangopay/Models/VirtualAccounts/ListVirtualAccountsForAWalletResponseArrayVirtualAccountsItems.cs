using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListVirtualAccountsForAWalletResponseArrayVirtualAccountsItems
{
    [JsonProperty("Object (Virtual Account)")]
    public VirtualAccountResponse? ObjectVirtualAccount { get; set; }
}
