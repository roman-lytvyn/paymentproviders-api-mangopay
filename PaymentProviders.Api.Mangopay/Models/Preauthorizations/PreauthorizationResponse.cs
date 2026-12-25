using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PreauthorizationResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorResponse? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public PreauthorizationResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("RemainingFunds")]
    public PreauthorizationResponseRemainingFunds? RemainingFunds { get; set; }

    [JsonProperty("AuthorizationDate")]
    public long? AuthorizationDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("PaymentStatus")]
    public string? PaymentStatus { get; set; }

    [JsonProperty("ExpirationDate")]
    public long? ExpirationDate { get; set; }

    [JsonProperty("PayInId")]
    public string? PayInId { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("SecureMode")]
    public string? SecureMode { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("SecureModeRedirectURL")]
    public string? SecureModeRedirectURL { get; set; }

    [JsonProperty("SecureModeNeeded")]
    public bool? SecureModeNeeded { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("SecurityInfo")]
    public AVSResult? SecurityInfo { get; set; }

    [JsonProperty("MultiCapture")]
    public bool? MultiCapture { get; set; }

    [JsonProperty("BrowserInfo")]
    public BrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserResponse? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserResponse? Shipping { get; set; }

    [JsonProperty("Requested3DSVersion")]
    public string? Requested3DSVersion { get; set; }

    [JsonProperty("Applied3DSVersion")]
    public string? Applied3DSVersion { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("PaymentCategory")]
    public string? PaymentCategory { get; set; }

    [JsonProperty("CardInfo")]
    public CardInfo? CardInfo { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }
}
