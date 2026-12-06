using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListBankAccountsForAUserResponse
{
    [JsonProperty("Array (Bank Accounts)")]
    public List<ListBankAccountsForAUserResponseArrayBankAccountsItems>? ArrayBankAccounts { get; set; }
}
