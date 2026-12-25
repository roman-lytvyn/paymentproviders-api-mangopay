using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateASatispayPayInRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateASatispayPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateASatispayPayInRequestFees? Fees { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }
}
