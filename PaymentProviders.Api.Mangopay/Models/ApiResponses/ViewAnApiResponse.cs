using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnApiResponse
{
    [JsonProperty("StatusCode")]
    public string? StatusCode { get; set; }

    [JsonProperty("ContentLength")]
    public string? ContentLength { get; set; }

    [JsonProperty("ContentType")]
    public string? ContentType { get; set; }

    [JsonProperty("Date")]
    public string? Date { get; set; }

    [JsonProperty("RequestURL")]
    public string? RequestURL { get; set; }

    [JsonProperty("Resource")]
    public Dictionary<string, dynamic>? Resource { get; set; }
}
