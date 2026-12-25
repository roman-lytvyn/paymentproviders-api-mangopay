using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferAUD
{
    [JsonProperty("BSB")]
    public string? BSB { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }
}
