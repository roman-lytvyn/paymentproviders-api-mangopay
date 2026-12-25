using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListTransactionsResponseArrayTransactionsItems
{
    [JsonProperty("Object (transaction)")]
    public TransactionResponse? ObjectTransaction { get; set; }
}
