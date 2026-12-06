using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ExtendedPreauthorizationResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ExpirationDate")]
    public long? ExpirationDate { get; set; }

    [JsonProperty("AuthorizationDate")]
    public long? AuthorizationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorResponse? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public ExtendedPreauthorizationResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("PaymentStatus")]
    public string? PaymentStatus { get; set; }

    [JsonProperty("PayinsLinked")]
    public ExtendedPreauthorizationResponsePayinsLinked? PayinsLinked { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserResponse? Shipping { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("SecureModeRedirectURL")]
    public string? SecureModeRedirectURL { get; set; }

    [JsonProperty("SecureModeNeeded")]
    public bool? SecureModeNeeded { get; set; }

    [JsonProperty("BrowserInfo")]
    public BrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserResponse? Billing { get; set; }

    [JsonProperty("Requested3DSVersion")]
    public string? Requested3DSVersion { get; set; }

    [JsonProperty("Applied3DSVersion")]
    public string? Applied3DSVersion { get; set; }

    [JsonProperty("CardInfo")]
    public CardInfo? CardInfo { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("PaypalBuyerAccountEmail")]
    public string? PaypalBuyerAccountEmail { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("CancelURL")]
    public string? CancelURL { get; set; }

    [JsonProperty("PaypalOrderID")]
    public string? PaypalOrderID { get; set; }

    [JsonProperty("BuyerCountry")]
    public string? BuyerCountry { get; set; }

    [JsonProperty("BuyerFirstname")]
    public string? BuyerFirstname { get; set; }

    [JsonProperty("BuyerPhone")]
    public string? BuyerPhone { get; set; }

    [JsonProperty("BuyerLastname")]
    public string? BuyerLastname { get; set; }

    [JsonProperty("PaypalPayerID")]
    public string? PaypalPayerID { get; set; }

    [JsonProperty("Trackings")]
    public List<PayPalExtendedPreauthorizationResponseTrackingsItems>? Trackings { get; set; }

    [JsonProperty("LineItems")]
    public List<PayPalExtendedPreauthorizationResponseLineItemsItems>? LineItems { get; set; }

    [JsonProperty("RedirectURL")]
    public string? RedirectURL { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }
}
