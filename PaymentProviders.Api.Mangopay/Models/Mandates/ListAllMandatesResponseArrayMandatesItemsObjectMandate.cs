using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllMandatesResponseArrayMandatesItemsObjectMandate
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }
}
