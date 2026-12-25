using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class KYCDocumentResponse
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("Flags")]
    public List<string>? Flags { get; set; }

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
