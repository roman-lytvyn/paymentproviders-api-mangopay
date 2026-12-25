using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAWalletsReportRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("DownloadFormat")]
    public string? DownloadFormat { get; set; }

    [JsonProperty("CallbackURL")]
    public string? CallbackURL { get; set; }

    [JsonProperty("Sort")]
    public string? Sort { get; set; }

    [JsonProperty("Preview")]
    public bool? Preview { get; set; }

    [JsonProperty("Filters")]
    public CreateAWalletsReportRequestFilters? Filters { get; set; }

    [JsonProperty("Columns")]
    public List<string>? Columns { get; set; }
}
