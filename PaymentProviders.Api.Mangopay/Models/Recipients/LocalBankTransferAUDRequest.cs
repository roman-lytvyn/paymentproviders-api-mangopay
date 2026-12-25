using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferAUDRequest
{
    [JsonProperty("BSB")]
    public string? BSB { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }
}
