using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class BlikCreateBlikPayinRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public BlikCreateBlikPayinRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public BlikCreateBlikPayinRequestFees? Fees { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Code")]
    public string? Code { get; set; }

    [JsonProperty("BrowserInfo")]
    public CreateAblikPayInWithCodeRequestBrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }
}
