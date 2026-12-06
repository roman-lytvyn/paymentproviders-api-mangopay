using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAReportRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("DownloadFormat")]
    public string? DownloadFormat { get; set; }

    [JsonProperty("Sort")]
    public string? Sort { get; set; }

    [JsonProperty("AfterDate")]
    public long? AfterDate { get; set; }

    [JsonProperty("BeforeDate")]
    public long? BeforeDate { get; set; }

    [JsonProperty("Columns")]
    public List<string>? Columns { get; set; }

    [JsonProperty("ReportType")]
    public string? ReportType { get; set; }

    [JsonProperty("Filters")]
    public CreateAReportRequestFilters? Filters { get; set; }

    [JsonProperty("DateRangeBy")]
    public string? DateRangeBy { get; set; }
}
