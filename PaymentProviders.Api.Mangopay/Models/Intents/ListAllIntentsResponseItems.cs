using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllIntentsResponseItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ExternalData")]
    public ListAllIntentsResponseItemsExternalData? ExternalData { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }
}
