using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAKlarnaPayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAKlarnaPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateAKlarnaPayInRequestFees? Fees { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("Billing")]
    public CreateAKlarnaPayInRequestBilling? Billing { get; set; }

    [JsonProperty("Shipping")]
    public CreateAKlarnaPayInRequestShipping? Shipping { get; set; }

    [JsonProperty("LineItems")]
    public List<CreateAKlarnaPayInRequestLineItemsItems>? LineItems { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("Phone")]
    public string? Phone { get; set; }

    [JsonProperty("AdditionalData")]
    public string? AdditionalData { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }
}
