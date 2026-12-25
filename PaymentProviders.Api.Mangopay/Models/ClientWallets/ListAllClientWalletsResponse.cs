using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllClientWalletsResponse
{
    [JsonProperty("Array (Client Wallets)")]
    public List<ListAllClientWalletsResponseArrayClientWalletsItems>? ArrayClientWallets { get; set; }
}
