using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class ApplePayPayInResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorResponse? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public ApplePayPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public ApplePayPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public ApplePayPayInResponseFees? Fees { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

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

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("SecurityInfo")]
    public AVSResult? SecurityInfo { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("BrowserInfo")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("Billing")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Billing { get; set; }

    [JsonProperty("Shipping")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Shipping { get; set; }

    [JsonProperty("Requested3DSVersion")]
    public string? Requested3DSVersion { get; set; }

    [JsonProperty("Applied3DSVersion")]
    public string? Applied3DSVersion { get; set; }

    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("PaymentCategory")]
    public string? PaymentCategory { get; set; }

    [JsonProperty("CardInfo")]
    public CardInfo? CardInfo { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }
}
