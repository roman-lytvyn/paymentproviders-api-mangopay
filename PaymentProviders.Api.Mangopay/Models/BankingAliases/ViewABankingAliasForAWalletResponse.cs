using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewABankingAliasForAWalletResponse
{
    [JsonProperty("Array (Banking Alias)")]
    public List<ViewABankingAliasForAWalletResponseArrayBankingAliasItems>? ArrayBankingAlias { get; set; }
}
