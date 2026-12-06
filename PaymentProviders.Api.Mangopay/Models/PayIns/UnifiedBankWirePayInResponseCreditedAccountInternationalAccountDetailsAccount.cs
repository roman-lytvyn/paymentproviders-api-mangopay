using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseCreditedAccountInternationalAccountDetailsAccount
{
    [JsonProperty("Iban")]
    public string? Iban { get; set; }

    [JsonProperty("Bic")]
    public string? Bic { get; set; }
}
