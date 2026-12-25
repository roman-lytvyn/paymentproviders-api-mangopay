using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PayoutRefundResponseDebitedFunds
{
    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }
}
