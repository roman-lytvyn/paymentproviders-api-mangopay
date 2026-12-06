using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAQuotedConversionBetweenClientWalletsRequest
{
    [JsonProperty("QuoteId")]
    public string? QuoteId { get; set; }

    [JsonProperty("DebitedWalletType")]
    public string? DebitedWalletType { get; set; }

    [JsonProperty("CreditedWalletType")]
    public string? CreditedWalletType { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
