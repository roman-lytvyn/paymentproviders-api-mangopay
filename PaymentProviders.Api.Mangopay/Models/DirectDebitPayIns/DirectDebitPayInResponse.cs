using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DirectDebitPayInResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorResponse? FlowDescriptor { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }

    [JsonProperty("ChargeDate")]
    public long? ChargeDate { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Nature")]
    public string? Nature { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("CreditedFunds")]
    public DirectDebitPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("DebitedFunds")]
    public DirectDebitPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public DirectDebitPayInResponseFees? Fees { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("MandateId")]
    public string? MandateId { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }
}
