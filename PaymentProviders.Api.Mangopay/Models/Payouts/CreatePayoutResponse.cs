using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreatePayoutResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CreditedUserId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreatePayoutResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public CreatePayoutResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreatePayoutResponseFees? Fees { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Nature")]
    public string? Nature { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("BankAccountId")]
    public string? BankAccountId { get; set; }

    [JsonProperty("BankWireRef")]
    public string? BankWireRef { get; set; }

    [JsonProperty("ModeRequested")]
    public string? ModeRequested { get; set; }

    [JsonProperty("ModeApplied")]
    public string? ModeApplied { get; set; }

    [JsonProperty("FallbackReason")]
    public CreatePayoutResponseFallbackReason? FallbackReason { get; set; }

    [JsonProperty("EndToEndId")]
    public string? EndToEndId { get; set; }

    [JsonProperty("PaymentRef")]
    public CreatePayoutResponsePaymentRef? PaymentRef { get; set; }

    [JsonProperty("RecipientVerificationOfPayee")]
    public RecipientVerificationOfPayeePayout? RecipientVerificationOfPayee { get; set; }

    [JsonProperty("RecipientId")]
    public string? RecipientId { get; set; }

    [JsonProperty("ChargeBearer")]
    public string? ChargeBearer { get; set; }
}
