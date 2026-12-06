using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseCreditedAccount
{
    [JsonProperty("LocalAccountDetails")]
    public UnifiedBankWirePayInResponseCreditedAccountLocalAccountDetails? LocalAccountDetails { get; set; }

    [JsonProperty("InternationalAccountDetails")]
    public UnifiedBankWirePayInResponseCreditedAccountInternationalAccountDetails? InternationalAccountDetails { get; set; }
}
