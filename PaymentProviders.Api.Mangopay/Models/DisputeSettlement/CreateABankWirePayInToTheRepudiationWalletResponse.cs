using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateABankWirePayInToTheRepudiationWalletResponse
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

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateABankWirePayInToTheRepudiationWalletResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public CreateABankWirePayInToTheRepudiationWalletResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateABankWirePayInToTheRepudiationWalletResponseFees? Fees { get; set; }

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

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("DeclaredDebitedFunds")]
    public CreateABankWirePayInToTheRepudiationWalletResponseDeclaredDebitedFunds? DeclaredDebitedFunds { get; set; }

    [JsonProperty("DeclaredFees")]
    public CreateABankWirePayInToTheRepudiationWalletResponseDeclaredFees? DeclaredFees { get; set; }

    [JsonProperty("WireReference")]
    public string? WireReference { get; set; }

    [JsonProperty("BankAccount")]
    public CreateABankWirePayInToTheRepudiationWalletResponseBankAccount? BankAccount { get; set; }
}
