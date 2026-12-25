using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListIDVSessionsForAUserResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("LastUpdate")]
    public long? LastUpdate { get; set; }
}
