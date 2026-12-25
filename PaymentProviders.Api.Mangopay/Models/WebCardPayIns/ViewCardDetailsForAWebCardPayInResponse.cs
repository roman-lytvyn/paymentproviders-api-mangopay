using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewCardDetailsForAWebCardPayInResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("ExpirationDate")]
    public string? ExpirationDate { get; set; }

    [JsonProperty("Alias")]
    public string? Alias { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Fingerprint")]
    public string? Fingerprint { get; set; }
}
