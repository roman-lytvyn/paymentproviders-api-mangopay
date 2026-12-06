using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PaymentDataApplePay
{
    [JsonProperty("TokenData")]
    public string? TokenData { get; set; }

    [JsonProperty("TransactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("Network")]
    public string? Network { get; set; }
}
