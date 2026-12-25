using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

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
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Resource { get; set; }
}
