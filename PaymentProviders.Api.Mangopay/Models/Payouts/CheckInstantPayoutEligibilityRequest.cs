using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CheckInstantPayoutEligibilityRequest
{
    [JsonProperty("PayoutModeRequested")]
    public string? PayoutModeRequested { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CheckInstantPayoutEligibilityRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CheckInstantPayoutEligibilityRequestFees? Fees { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("BankAccountId")]
    public string? BankAccountId { get; set; }

    [JsonProperty("BankWireRef")]
    public string? BankWireRef { get; set; }
}
