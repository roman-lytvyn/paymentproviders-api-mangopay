using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIBANBankAccountRequest
{
    [JsonProperty("OwnerAddress")]
    public AddressPlatformHeadquarters? OwnerAddress { get; set; }

    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
