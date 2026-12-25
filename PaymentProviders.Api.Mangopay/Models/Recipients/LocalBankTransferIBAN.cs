using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferIBAN
{
    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }
}
