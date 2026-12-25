using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateABancontactPayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateABancontactPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateABancontactPayInRequestFees? Fees { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Recurring")]
    public bool? Recurring { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("PaymentFlow")]
    public string? PaymentFlow { get; set; }
}
