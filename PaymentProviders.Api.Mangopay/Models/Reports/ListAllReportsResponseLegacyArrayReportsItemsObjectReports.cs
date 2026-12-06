using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllReportsResponseLegacyArrayReportsItemsObjectReports
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ReportDate")]
    public long? ReportDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("DownloadFormat")]
    public string? DownloadFormat { get; set; }

    [JsonProperty("DownloadURL")]
    public string? DownloadURL { get; set; }

    [JsonProperty("CallbackURL")]
    public string? CallbackURL { get; set; }

    [JsonProperty("ReportType")]
    public string? ReportType { get; set; }

    [JsonProperty("Sort")]
    public string? Sort { get; set; }

    [JsonProperty("Preview")]
    public bool? Preview { get; set; }

    [JsonProperty("Filters")]
    public BeforeDateAfterDateType? Filters { get; set; }

    [JsonProperty("Columns")]
    public List<string>? Columns { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }
}
