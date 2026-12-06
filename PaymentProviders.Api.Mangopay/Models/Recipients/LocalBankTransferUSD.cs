using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferUSD
{
    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("ABA")]
    public string? ABA { get; set; }

    [JsonProperty("FFC")]
    public string? FFC { get; set; }
}
