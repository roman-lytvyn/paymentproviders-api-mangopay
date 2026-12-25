using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListBankAccountsForAUserResponseArrayBankAccountsItems
{
    [JsonProperty("Object (Bank Accounts)")]
    public ListBankAccountsForAUserResponseArrayBankAccountsItemsObjectBankAccounts? ObjectBankAccounts { get; set; }
}
