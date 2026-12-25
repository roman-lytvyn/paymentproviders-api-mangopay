using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllDisputeDocumentsResponseArrayDisputeDocumentsItemsObjectDisputeDocument
{
    [JsonProperty("DisputeId")]
    public string? DisputeId { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ProcessedDate")]
    public long? ProcessedDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("RefusedReasonType")]
    public string? RefusedReasonType { get; set; }

    [JsonProperty("RefusedReasonMessage")]
    public string? RefusedReasonMessage { get; set; }
}
