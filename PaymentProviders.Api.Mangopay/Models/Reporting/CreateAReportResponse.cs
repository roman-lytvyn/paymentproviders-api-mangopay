using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAReportResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ReportDate")]
    public long? ReportDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("DownloadFormat")]
    public string? DownloadFormat { get; set; }

    [JsonProperty("DownloadURL")]
    public string? DownloadURL { get; set; }

    [JsonProperty("ReportType")]
    public string? ReportType { get; set; }

    [JsonProperty("Sort")]
    public string? Sort { get; set; }

    [JsonProperty("DateRangeBy")]
    public string? DateRangeBy { get; set; }

    [JsonProperty("AfterDate")]
    public long? AfterDate { get; set; }

    [JsonProperty("BeforeDate")]
    public long? BeforeDate { get; set; }

    [JsonProperty("Filters")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Filters { get; set; }

    [JsonProperty("Columns")]
    public List<CreateAReportResponseColumnsItems>? Columns { get; set; }
}
