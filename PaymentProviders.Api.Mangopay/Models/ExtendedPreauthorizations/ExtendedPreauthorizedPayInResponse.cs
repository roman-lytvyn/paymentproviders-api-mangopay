using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ExtendedPreauthorizedPayInResponse
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("ExtendedPreauthorizationId")]
    public string? ExtendedPreauthorizationId { get; set; }

    [JsonProperty("DepositId")]
    public string? DepositId { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Nature")]
    public string? Nature { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("DebitedFunds")]
    public ExtendedPreauthorizedPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public ExtendedPreauthorizedPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public ExtendedPreauthorizedPayInResponseFees? Fees { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }
}
