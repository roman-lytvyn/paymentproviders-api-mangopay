using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnExtendedPreauthorizedPayInRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("ExtendedPreauthorizationId")]
    public string? ExtendedPreauthorizationId { get; set; }

    [JsonProperty("DepositId")]
    public string? DepositId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAnExtendedPreauthorizedPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateAnExtendedPreauthorizedPayInRequestFees? Fees { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
