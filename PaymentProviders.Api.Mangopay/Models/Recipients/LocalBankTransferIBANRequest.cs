using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferIBANRequest
{
    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }
}
