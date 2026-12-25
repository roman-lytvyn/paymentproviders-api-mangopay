using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllReportsResponseArrayReportsItemsObjectReports
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("ReportType")]
    public string? ReportType { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("LastUpdated")]
    public long? LastUpdated { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }
}
