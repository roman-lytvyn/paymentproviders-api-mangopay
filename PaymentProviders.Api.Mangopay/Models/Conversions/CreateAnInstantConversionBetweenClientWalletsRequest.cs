using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnInstantConversionBetweenClientWalletsRequest
{
    [JsonProperty("DebitedWalletType")]
    public string? DebitedWalletType { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAnInstantConversionBetweenClientWalletsRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedWalletType")]
    public string? CreditedWalletType { get; set; }

    [JsonProperty("CreditedFunds")]
    public CreateAnInstantConversionBetweenClientWalletsRequestCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
