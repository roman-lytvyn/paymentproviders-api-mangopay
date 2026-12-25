using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAQuotedConversionBetweenUserWalletsRequest
{
    [JsonProperty("QuoteId")]
    public string? QuoteId { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
