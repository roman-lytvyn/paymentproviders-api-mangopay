using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RepudiationRefundResponse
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
    public string? CreditedUserId { get; set; }

    [JsonProperty("DebitedFunds")]
    public RepudiationRefundResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public RepudiationRefundResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public RepudiationRefundResponseFees? Fees { get; set; }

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

    [JsonProperty("InitialTransactionId")]
    public string? InitialTransactionId { get; set; }

    [JsonProperty("InitialTransactionType")]
    public string? InitialTransactionType { get; set; }

    [JsonProperty("InitialTransactionNature")]
    public string? InitialTransactionNature { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("RefundReason")]
    public RepudiationRefundResponseRefundReason? RefundReason { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }
}
