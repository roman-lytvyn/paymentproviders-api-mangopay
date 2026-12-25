using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferTRYRequest
{
    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BeneficiaryIdentificationValue")]
    public string? BeneficiaryIdentificationValue { get; set; }
}
