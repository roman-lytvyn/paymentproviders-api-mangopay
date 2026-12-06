using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferTRY
{
    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BeneficiaryIdentificationValue")]
    public string? BeneficiaryIdentificationValue { get; set; }
}
