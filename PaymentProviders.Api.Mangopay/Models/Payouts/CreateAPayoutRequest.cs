using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAPayoutRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAPayoutRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateAPayoutRequestFees? Fees { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("RecipientId")]
    public string? RecipientId { get; set; }

    [JsonProperty("BankAccountId")]
    public string? BankAccountId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("BankWireRef")]
    public string? BankWireRef { get; set; }

    [JsonProperty("PayoutModeRequested")]
    public string? PayoutModeRequested { get; set; }

    [JsonProperty("PaymentRef")]
    public CreateAPayoutRequestPaymentRef? PaymentRef { get; set; }

    [JsonProperty("ChargeBearer")]
    public string? ChargeBearer { get; set; }
}
