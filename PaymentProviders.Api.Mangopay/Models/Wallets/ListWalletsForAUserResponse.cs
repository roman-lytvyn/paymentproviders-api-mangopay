using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListWalletsForAUserResponse
{
    [JsonProperty("Array (Wallets)")]
    public List<ListWalletsForAUserResponseArrayWalletsItems>? ArrayWallets { get; set; }
}
