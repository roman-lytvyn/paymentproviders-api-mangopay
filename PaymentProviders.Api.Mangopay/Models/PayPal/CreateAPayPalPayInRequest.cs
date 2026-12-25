using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAPayPalPayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAPayPalPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateAPayPalPayInRequestFees? Fees { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Shipping")]
    public CreateAPayPalPayInRequestShipping? Shipping { get; set; }

    [JsonProperty("LineItems")]
    public List<CreateAPayPalPayInRequestLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("CancelURL")]
    public string? CancelURL { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }

    [JsonProperty("DataCollectionId")]
    public string? DataCollectionId { get; set; }
}
