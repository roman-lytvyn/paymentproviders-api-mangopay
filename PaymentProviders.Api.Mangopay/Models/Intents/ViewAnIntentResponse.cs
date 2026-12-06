using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIntentResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("AvailableAmountToSplit")]
    public long? AvailableAmountToSplit { get; set; }

    [JsonProperty("UnfundedAmount")]
    public long? UnfundedAmount { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("PlatformFeesAmount")]
    public long? PlatformFeesAmount { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("NextActions")]
    public string? NextActions { get; set; }

    [JsonProperty("ExternalData")]
    public ExternalProcessingDateExternalProviderReferenceExternalMerchantReference? ExternalData { get; set; }

    [JsonProperty("Buyer")]
    public BuyerId? Buyer { get; set; }

    [JsonProperty("LineItems")]
    public List<LineItemsIntent>? LineItems { get; set; }

    [JsonProperty("Captures")]
    public List<ViewAnIntentResponseCapturesItems>? Captures { get; set; }

    [JsonProperty("Refunds")]
    public List<ViewAnIntentResponseRefundsItems>? Refunds { get; set; }

    [JsonProperty("Disputes")]
    public List<ViewAnIntentResponseDisputesItems>? Disputes { get; set; }

    [JsonProperty("Cancels")]
    public List<ViewAnIntentResponseCancelsItems>? Cancels { get; set; }

    [JsonProperty("Splits")]
    public List<ViewAnIntentResponseSplitsItems>? Splits { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("SettlementIds")]
    public List<string>? SettlementIds { get; set; }
}
