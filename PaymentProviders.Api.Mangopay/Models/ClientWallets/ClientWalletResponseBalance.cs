using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ClientWalletResponseBalance
{
    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }
}
