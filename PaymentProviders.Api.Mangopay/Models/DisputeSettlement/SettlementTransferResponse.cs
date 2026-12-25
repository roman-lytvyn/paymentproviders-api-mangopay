using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SettlementTransferResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("DebitedFunds")]
    public SettlementTransferResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public SettlementTransferResponseFees? Fees { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("CreditedFunds")]
    public SettlementTransferResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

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

    [JsonProperty("RepudiationId")]
    public string? RepudiationId { get; set; }
}
