using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListVirtualAccountsForAWalletResponse
{
    [JsonProperty("Array (Virtual Accounts)")]
    public List<ListVirtualAccountsForAWalletResponseArrayVirtualAccountsItems>? ArrayVirtualAccounts { get; set; }
}
