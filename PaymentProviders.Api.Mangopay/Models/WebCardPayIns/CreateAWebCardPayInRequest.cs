using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAWebCardPayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAWebCardPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateAWebCardPayInRequestFees? Fees { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("TemplateURLOptions")]
    public CreateAWebCardPayInRequestTemplateUrlOptions? TemplateURLOptions { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("SecureMode")]
    public string? SecureMode { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserRequest? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserRequest? Shipping { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }

    [JsonProperty("MarketplaceData")]
    public MarketplaceDataRequest? MarketplaceData { get; set; }

    [Obsolete("Deprecated by Mangopay.")]
    [JsonProperty("Bic")]
    public string? Bic { get; set; }
}
