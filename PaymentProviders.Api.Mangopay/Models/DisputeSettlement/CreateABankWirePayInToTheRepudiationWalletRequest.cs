using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateABankWirePayInToTheRepudiationWalletRequest
{
    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DeclaredDebitedFunds")]
    public CreateABankWirePayInToTheRepudiationWalletRequestDeclaredDebitedFunds? DeclaredDebitedFunds { get; set; }
}
