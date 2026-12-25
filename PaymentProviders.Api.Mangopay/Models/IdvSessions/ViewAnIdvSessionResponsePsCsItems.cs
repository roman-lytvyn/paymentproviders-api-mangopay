using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIdvSessionResponsePsCsItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("HostedUrl")]
    public string? HostedUrl { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }

    [JsonProperty("Data")]
    public List<ViewAnIdvSessionResponsePsCsItemsDataItems>? Data { get; set; }
}
