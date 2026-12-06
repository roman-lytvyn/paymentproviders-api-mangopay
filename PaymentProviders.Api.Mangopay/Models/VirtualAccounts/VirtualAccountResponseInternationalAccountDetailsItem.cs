using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountResponseInternationalAccountDetailsItem
{
    [JsonProperty("Address")]
    public VirtualAccountAddress? Address { get; set; }

    [JsonProperty("Account")]
    public VirtualAccountResponseInternationalAccountDetailsItemAccount? Account { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }
}
