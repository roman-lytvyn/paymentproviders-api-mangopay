using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewABankingAliasForAWalletResponseArrayBankingAliasItems
{
    [JsonProperty("Object (Banking Alias)")]
    public ViewABankingAliasForAWalletResponseArrayBankingAliasItemsObjectBankingAlias? ObjectBankingAlias { get; set; }
}
