using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIdvSessionResponseChecksItems
{
    [JsonProperty("CheckId")]
    public string? CheckId { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("CheckStatus")]
    public string? CheckStatus { get; set; }

    [JsonProperty("Reasons")]
    public List<ViewAnIdvSessionResponseChecksItemsReasonsItems>? Reasons { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }

    [JsonProperty("Data")]
    public List<ViewAnIdvSessionResponseChecksItemsDataItems>? Data { get; set; }
}
