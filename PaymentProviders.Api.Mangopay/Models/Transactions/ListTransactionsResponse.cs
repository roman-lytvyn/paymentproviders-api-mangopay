using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListTransactionsResponse
{
    [JsonProperty("Array (Transactions)")]
    public List<ListTransactionsResponseArrayTransactionsItems>? ArrayTransactions { get; set; }
}
