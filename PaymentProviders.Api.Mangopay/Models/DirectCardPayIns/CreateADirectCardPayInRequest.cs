using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateADirectCardPayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateADirectCardPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateADirectCardPayInRequestFees? Fees { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("SecureMode")]
    public string? SecureMode { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("BrowserInfo")]
    public BrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserRequest? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserRequest? Shipping { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("PaymentCategory")]
    public string? PaymentCategory { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }

    [JsonProperty("MarketplaceData")]
    public MarketplaceDataRequest? MarketplaceData { get; set; }
}
