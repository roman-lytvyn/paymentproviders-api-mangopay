using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateABankWirePayInToTheRepudiationWalletResponseBankAccount
{
    [JsonProperty("OwnerAddress")]
    public Address? OwnerAddress { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }
}
