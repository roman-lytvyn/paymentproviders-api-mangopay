using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseCreditedAccountLocalAccountDetails
{
    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("AccountOwner")]
    public string? AccountOwner { get; set; }

    [JsonProperty("Address")]
    public UnifiedBankWirePayInResponseCreditedAccountLocalAccountDetailsAddress? Address { get; set; }

    [JsonProperty("Account")]
    public UnifiedBankWirePayInResponseCreditedAccountLocalAccountDetailsAccount? Account { get; set; }
}
