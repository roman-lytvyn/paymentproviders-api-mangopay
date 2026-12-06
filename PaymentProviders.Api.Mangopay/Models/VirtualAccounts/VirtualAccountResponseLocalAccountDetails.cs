using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountResponseLocalAccountDetails
{
    [JsonProperty("Address")]
    public VirtualAccountAddress? Address { get; set; }

    [JsonProperty("Account")]
    public VirtualAccountResponseLocalAccountDetailsAccount? Account { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }
}
