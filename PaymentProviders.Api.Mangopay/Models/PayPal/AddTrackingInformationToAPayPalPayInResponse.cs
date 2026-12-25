using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AddTrackingInformationToAPayPalPayInResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public AddTrackingInformationToAPayPalPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public AddTrackingInformationToAPayPalPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public AddTrackingInformationToAPayPalPayInResponseFees? Fees { get; set; }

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

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("RedirectURL")]
    public string? RedirectURL { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Shipping")]
    public AddTrackingInformationToAPayPalPayInResponseShipping? Shipping { get; set; }

    [JsonProperty("LineItems")]
    public List<AddTrackingInformationToAPayPalPayInResponseLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("PaypalBuyerAccountEmail")]
    public string? PaypalBuyerAccountEmail { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("Trackings")]
    public List<AddTrackingInformationToAPayPalPayInResponseTrackingsItems>? Trackings { get; set; }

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
}
