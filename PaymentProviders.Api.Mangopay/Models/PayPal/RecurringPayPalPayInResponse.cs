using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecurringPayPalPayInResponse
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
    public RecurringPayPalPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public RecurringPayPalPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public RecurringPayPalPayInResponseFees? Fees { get; set; }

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
    public RecurringPayPalPayInResponseShipping? Shipping { get; set; }

    [JsonProperty("LineItems")]
    public List<RecurringPayPalPayInResponseLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("PaypalBuyerAccountEmail")]
    public string? PaypalBuyerAccountEmail { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("Trackings")]
    public List<RecurringPayPalPayInResponseTrackingsItems>? Trackings { get; set; }

    [JsonProperty("CancelURL")]
    public string? CancelURL { get; set; }

    [JsonProperty("PaypalPayerID")]
    public string? PaypalPayerID { get; set; }

    [JsonProperty("BuyerCountry")]
    public string? BuyerCountry { get; set; }

    [JsonProperty("BuyerFirstname")]
    public string? BuyerFirstname { get; set; }

    [JsonProperty("BuyerLastname")]
    public string? BuyerLastname { get; set; }

    [JsonProperty("BuyerPhone")]
    public string? BuyerPhone { get; set; }

    [JsonProperty("PaypalOrderID")]
    public string? PaypalOrderID { get; set; }

    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }
}
