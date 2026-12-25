using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PaypalCreateRecurringPaypalPayinRequest
{
    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("CancelURL")]
    public string? CancelURL { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Shipping")]
    public PaypalCreateRecurringPaypalPayinRequestShipping? Shipping { get; set; }

    [JsonProperty("LineItems")]
    public List<PaypalCreateRecurringPaypalPayinRequestLineItemsItem>? LineItems { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("DataCollectionId")]
    public string? DataCollectionId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateARecurringPayPalPayInMitRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateARecurringPayPalPayInMitRequestFees? Fees { get; set; }
}
