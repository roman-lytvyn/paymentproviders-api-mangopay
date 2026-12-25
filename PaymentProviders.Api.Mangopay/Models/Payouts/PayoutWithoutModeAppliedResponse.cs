using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class PayoutWithoutModeAppliedResponse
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
    public PayoutWithoutModeAppliedResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public PayoutWithoutModeAppliedResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public PayoutWithoutModeAppliedResponseFees? Fees { get; set; }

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
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("BankAccountId")]
    public string? BankAccountId { get; set; }

    [JsonProperty("BankWireRef")]
    public string? BankWireRef { get; set; }

    [JsonProperty("PaymentRef")]
    public PayoutWithoutModeAppliedResponsePaymentRef? PaymentRef { get; set; }

    [JsonProperty("RecipientId")]
    public string? RecipientId { get; set; }
}
