using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAUSBankAccountRequest
{
    [JsonProperty("OwnerAddress")]
    public AddressPlatformHeadquarters? OwnerAddress { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("ABA")]
    public string? ABA { get; set; }

    [JsonProperty("DepositAccountType")]
    public string? DepositAccountType { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
