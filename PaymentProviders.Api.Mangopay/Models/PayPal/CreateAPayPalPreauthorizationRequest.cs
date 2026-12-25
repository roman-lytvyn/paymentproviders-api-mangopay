using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAPayPalPreauthorizationRequest
{
    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAPayPalPreauthorizationRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("CancelURL")]
    public string? CancelURL { get; set; }

    [JsonProperty("DataCollectionId")]
    public string? DataCollectionId { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("Shipping")]
    public CreateAPayPalPreauthorizationRequestShipping? Shipping { get; set; }

    [JsonProperty("LineItems")]
    public List<CreateAPayPalPreauthorizationRequestLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }
}
