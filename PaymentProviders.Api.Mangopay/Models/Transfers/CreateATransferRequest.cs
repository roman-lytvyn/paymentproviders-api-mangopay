using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateATransferRequest
{
    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateATransferRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateATransferRequestFees? Fees { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
