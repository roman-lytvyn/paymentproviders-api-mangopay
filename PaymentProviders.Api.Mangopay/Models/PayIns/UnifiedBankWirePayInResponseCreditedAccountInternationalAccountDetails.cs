using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseCreditedAccountInternationalAccountDetails
{
    [JsonProperty("AccountOwner")]
    public string? AccountOwner { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("Account")]
    public UnifiedBankWirePayInResponseCreditedAccountInternationalAccountDetailsAccount? Account { get; set; }

    [JsonProperty("Address")]
    public UnifiedBankWirePayInResponseCreditedAccountInternationalAccountDetailsAddress? Address { get; set; }
}
