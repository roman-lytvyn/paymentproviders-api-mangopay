using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputesResponseArrayDisputesItemsObjectDispute
{
    [JsonProperty("InitialTransactionId")]
    public string? InitialTransactionId { get; set; }

    [JsonProperty("InitialTransactionType")]
    public string? InitialTransactionType { get; set; }

    [JsonProperty("InitialTransactionNature")]
    public string? InitialTransactionNature { get; set; }

    [JsonProperty("DisputeType")]
    public string? DisputeType { get; set; }

    [JsonProperty("ContestDeadlineDate")]
    public long? ContestDeadlineDate { get; set; }

    [JsonProperty("DisputedFunds")]
    public ListAllDisputesResponseArrayDisputesItemsObjectDisputeDisputedFunds? DisputedFunds { get; set; }

    [JsonProperty("ContestedFunds")]
    public ListAllDisputesResponseArrayDisputesItemsObjectDisputeContestedFunds? ContestedFunds { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("StatusMessage")]
    public string? StatusMessage { get; set; }

    [JsonProperty("DisputeReason")]
    public ListAllDisputesResponseArrayDisputesItemsObjectDisputeDisputeReason? DisputeReason { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ClosedDate")]
    public long? ClosedDate { get; set; }

    [JsonProperty("RepudiationId")]
    public string? RepudiationId { get; set; }
}
