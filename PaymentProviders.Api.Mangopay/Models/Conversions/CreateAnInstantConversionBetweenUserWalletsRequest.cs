using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnInstantConversionBetweenUserWalletsRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAnInstantConversionBetweenUserWalletsRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public CreateAnInstantConversionBetweenUserWalletsRequestCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public QuoteFeesRequest? Fees { get; set; }

    [JsonProperty("UserMargin")]
    public QuoteUserMarginRequest? UserMargin { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
