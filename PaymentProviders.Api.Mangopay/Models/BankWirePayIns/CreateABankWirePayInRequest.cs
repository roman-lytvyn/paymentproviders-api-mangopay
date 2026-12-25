using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateABankWirePayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("DeclaredDebitedFunds")]
    public CreateABankWirePayInRequestDeclaredDebitedFunds? DeclaredDebitedFunds { get; set; }

    [JsonProperty("DeclaredFees")]
    public CreateABankWirePayInRequestDeclaredFees? DeclaredFees { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }
}
