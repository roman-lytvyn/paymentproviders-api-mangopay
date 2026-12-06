using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PSCSessionListItem
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("SessionId")]
    public string? SessionId { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("HostedUrl")]
    public string? HostedUrl { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }

    [JsonProperty("Data")]
    public List<PscSessionListItemDataItems>? Data { get; set; }

    [JsonProperty("MainSessionId")]
    public string? MainSessionId { get; set; }

    [JsonProperty("PscType")]
    public string? PscType { get; set; }
}
