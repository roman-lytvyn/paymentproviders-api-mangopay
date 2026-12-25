using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIDVSessionResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("HostedUrl")]
    public string? HostedUrl { get; set; }

    [JsonProperty("ReturnUrl")]
    public string? ReturnUrl { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }

    [JsonProperty("Checks")]
    public List<ViewAnIdvSessionResponseChecksItems>? Checks { get; set; }

    [JsonProperty("PSCs")]
    public List<ViewAnIdvSessionResponsePsCsItems>? PSCs { get; set; }
}
