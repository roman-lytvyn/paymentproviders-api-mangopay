using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class InternationalBankTransferResponse
{
    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }

    [JsonProperty("FFC")]
    public string? FFC { get; set; }
}
